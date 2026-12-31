using OpenCvSharp;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WpfDIAppTest1.Models;

namespace WpfDIAppTest1.Services
{
    public class OpenCvCameraService : ICameraService
    {
        private VideoCapture _capture;
        private bool _isAcquiring;
        private Task _acquisitionTask;
        private CancellationTokenSource _cts;
        private readonly object _lockObj = new object();

        // 用于模拟软触发的信号量
        private readonly SemaphoreSlim _triggerSignal = new SemaphoreSlim(0);
        private CameraTriggerMode _currentTriggerMode = CameraTriggerMode.Off;

        // 缓存待下发的参数（因为 OpenCV 有时在打开前设置无效，需要连接后统一下发）
        private readonly ConcurrentDictionary<string, object> _pendingParameters = new ConcurrentDictionary<string, object>();

        public bool IsConnected => _capture?.IsOpened() ?? false;
        public VideoCapture Capture => _capture;

        public event Action<ImageFrame>? OnFrameReceived;
        public event Action<bool>? ConnectionStateChanged;

        /// <summary>
        /// 初始化并连接相机
        /// 注意：OpenCV 不支持直接通过序列号/IP连接，这里尝试将传入的字符串解析为摄像头索引
        /// </summary>
        public Task<bool> ConnectAsync(string serialNumberOrIp)
        {
            return Task.Run(() =>
            {
                try
                {
                    ReleaseCapture();

                    // 尝试将传入的字符串解析为索引，如果失败则默认使用 0 号摄像头
                    int cameraIndex = 0;
                    if (!int.TryParse(serialNumberOrIp, out cameraIndex))
                    {
                        System.Diagnostics.Debug.WriteLine($"[OpenCV] 无法将 '{serialNumberOrIp}' 解析为索引，默认使用 0 号摄像头。");
                    }

                    // 使用 DSHOW 后端提高兼容性
                    _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);

                    if (!_capture.IsOpened())
                    {
                        ConnectionStateChanged?.Invoke(false);
                        return false;
                    }

                    // 基础配置
                    _capture.Set(VideoCaptureProperties.FourCC, FourCC.MJPG);
                    _capture.Set(VideoCaptureProperties.BufferSize, 1);

                    // 连接成功后，下发之前缓存的参数
                    ApplyAllParametersAsync().Wait();

                    ConnectionStateChanged?.Invoke(true);
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[OpenCV] 连接失败: {ex.Message}");
                    ConnectionStateChanged?.Invoke(false);
                    return false;
                }
            });
        }

        public void Disconnect()
        {
            StopAcquisitionAsync().GetAwaiter().GetResult();
            ReleaseCapture();
            ConnectionStateChanged?.Invoke(false);
        }

        public Task StartAcquisitionAsync()
        {
            if (_isAcquiring || !IsConnected) return Task.CompletedTask;

            _isAcquiring = true;
            _cts = new CancellationTokenSource();

            _acquisitionTask = Task.Run(() =>
            {
                Mat frame = new Mat();
                try
                {
                    while (_isAcquiring && !_cts.Token.IsCancellationRequested)
                    {
                        // 如果是软触发模式，等待触发信号
                        if (_currentTriggerMode == CameraTriggerMode.Software)
                        {
                            _triggerSignal.Wait(_cts.Token);
                        }

                        if (_capture.Grab() && _capture.Retrieve(frame) && !frame.Empty())
                        {
                            // 封装为 ImageFrame 并触发事件
                            var imageFrame = new ImageFrame
                            {
                                Frame = frame.Clone(), // 必须 Clone，防止底层内存被覆盖
                                Timestamp = DateTime.Now.Ticks
                            };
                            OnFrameReceived?.Invoke(imageFrame);
                        }
                    }
                }
                catch (OperationCanceledException) { }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"采集异常: {ex.Message}"); }
                finally { frame.Dispose(); }
            }, _cts.Token);

            return Task.CompletedTask;
        }

        public Task StopAcquisitionAsync()
        {
            _isAcquiring = false;
            _cts?.Cancel();
            _acquisitionTask?.Wait(TimeSpan.FromSeconds(2));
            _cts?.Dispose();
            return Task.CompletedTask;
        }

        /// <summary>
        /// 软触发拍照
        /// </summary>
        public void SoftwareTrigger()
        {
            if (_currentTriggerMode == CameraTriggerMode.Software)
            {
                _triggerSignal.Release();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[OpenCV] 当前不是软触发模式，SoftwareTrigger 无效。");
            }
        }

        /// <summary>
        /// 设置通用参数
        /// </summary>
        public bool SetParameter(string paramName, object value)
        {
            // 将参数存入缓存，以便连接后统一下发
            _pendingParameters[paramName] = value;

            if (!IsConnected) return false;

            lock (_lockObj)
            {
                try
                {
                    // 将字符串参数名映射为 OpenCV 的 VideoCaptureProperties
                    if (TryGetOpenCvProperty(paramName, out var prop))
                    {
                        double doubleValue = Convert.ToDouble(value);
                        return _capture.Set(prop, doubleValue);
                    }
                    return false;
                }
                catch { return false; }
            }
        }

        /// <summary>
        /// 获取当前参数值
        /// </summary>
        public object? GetParameter(string paramName)
        {
            if (!IsConnected) return null;

            lock (_lockObj)
            {
                if (TryGetOpenCvProperty(paramName, out var prop))
                {
                    return _capture.Get(prop);
                }
                return null;
            }
        }

        /// <summary>
        /// 设置触发模式
        /// 注意：普通 USB 摄像头不支持硬件触发，仅支持在代码层面模拟软触发
        /// </summary>
        public bool SetTriggerMode(CameraTriggerMode mode)
        {
            _currentTriggerMode = mode;
            System.Diagnostics.Debug.WriteLine($"[OpenCV] 触发模式已切换为: {mode} (注: OpenCV 仅支持软件层面的模拟触发)");
            return true;
        }

        /// <summary>
        /// 批量应用所有缓存的参数
        /// </summary>
        public Task ApplyAllParametersAsync()
        {
            return Task.Run(() =>
            {
                if (!IsConnected) return;
                foreach (var kvp in _pendingParameters)
                {
                    SetParameter(kvp.Key, kvp.Value);
                }
            });
        }

        /// <summary>
        /// 将常见的工业相机参数字符串映射为 OpenCV 枚举
        /// </summary>
        private bool TryGetOpenCvProperty(string paramName, out VideoCaptureProperties prop)
        {
            prop = VideoCaptureProperties.FrameWidth; // 默认值
            switch (paramName.ToLowerInvariant())
            {
                case "exposure":
                case "exposuretime":
                    prop = VideoCaptureProperties.Exposure; return true;
                case "gain":
                    prop = VideoCaptureProperties.Gain; return true;
                case "brightness":
                    prop = VideoCaptureProperties.Brightness; return true;
                case "contrast":
                    prop = VideoCaptureProperties.Contrast; return true;
                case "saturation":
                    prop = VideoCaptureProperties.Saturation; return true;
                case "gamma":
                    prop = VideoCaptureProperties.Gamma; return true;
                case "sharpness":
                    prop = VideoCaptureProperties.Sharpness; return true;
                case "width":
                case "framewidth":
                    prop = VideoCaptureProperties.FrameWidth; return true;
                case "height":
                case "frameheight":
                    prop = VideoCaptureProperties.FrameHeight; return true;
                case "fps":
                case "framerate":
                    prop = VideoCaptureProperties.Fps; return true;
                default:
                    return false; // OpenCV 不支持该参数
            }
        }

        private void ReleaseCapture()
        {
            lock (_lockObj)
            {
                if (_capture != null)
                {
                    _capture.Release();
                    _capture.Dispose();
                    _capture = null;
                }
            }
        }

        public void Dispose()
        {
            Disconnect();
            _triggerSignal?.Dispose();
        }
    }
}