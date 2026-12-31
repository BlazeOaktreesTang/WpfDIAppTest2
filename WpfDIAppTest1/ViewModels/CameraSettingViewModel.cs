using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfDIAppTest1.Services;

namespace WpfDIAppTest1.ViewModels
{

    public partial class CameraSettingViewModel : ObservableObject
    {
        private readonly ICameraService _cameraService;
        private readonly ICameraConfigService _configService;
        private readonly string _cameraId;
        private bool _isLoading = false;
        // 用于参数防抖的 Subject，避免高频调用相机 SDK
        private readonly Subject<(string ParamName, double Value)> _paramUpdateSubject;
        // 通过构造函数注入相机服务（由 DI 容器自动解析）
        public CameraSettingViewModel(ICameraService cameraService, ICameraConfigService configService, string cameraId)
        {
            _cameraService = cameraService;
            _configService = configService;
            _cameraId = cameraId;
            // 初始化防抖管道：参数改变后 300ms 内没有再次改变，才真正下发给相机
            _paramUpdateSubject = new Subject<(string, double)>();
            _paramUpdateSubject
                .Throttle(TimeSpan.FromMilliseconds(300))
                .ObserveOn(System.Reactive.Concurrency.DispatcherScheduler.Current)
                .Subscribe(tuple =>
                {
                    bool success = _cameraService.SetParameter(tuple.ParamName, tuple.Value);
                    if (!success)
                    {
                        System.Diagnostics.Debug.WriteLine($"[{_cameraId}] 设置参数 {tuple.ParamName} 失败");
                    }
                });
            cameraService.ConnectionStateChanged += OnConnectionStateChanged;
            LoadCurrentSettings();
        }

        #region 绑定属性 (使用 [ObservableProperty] 自动生成公共属性和通知逻辑)
        [ObservableProperty]
        private double _exposure;
        [ObservableProperty]
        private double _contrast;
        [ObservableProperty]
        private double _gamma;
        [ObservableProperty]
        private double _gain;
        [ObservableProperty]
        private double _brightness;
        [ObservableProperty]
        private double _imageThreshold;
        [ObservableProperty]
        private double _saturation;
        [ObservableProperty]
        private double _sharpness;
        [ObservableProperty]
        private string _cameraSetName;
        // 示例：下拉框选中的索引或值
        [ObservableProperty]
        private string _threshRect;
        [ObservableProperty]
        private string _threshMin;
        [ObservableProperty]
        private string _expressLimitMax;
        [ObservableProperty]
        private bool _isConnected;
        [ObservableProperty]
        private bool _isAcquiring;
        [ObservableProperty]
        private string _connectionStatus = "未连接";
        #endregion
        #region 属性变更钩子 (利用源生成器的 partial 方法实现防抖)
        // 当 Exposure 属性改变时，自动触发此方法
        partial void OnExposureChanged(double value)
        {
            if (!_isLoading)
                _paramUpdateSubject.OnNext(("Exposure", value));
        }
        partial void OnContrastChanged(double value)
        {
            if (!_isLoading)
                _paramUpdateSubject.OnNext(("Contrast", value));
        }
        partial void OnBrightnessChanged(double value)
        {
            if (!_isLoading)
                _paramUpdateSubject.OnNext(("Brightness", value));
        }
        partial void OnGammaChanged(double value)
        {
            if (!_isLoading)
                _paramUpdateSubject.OnNext(("Gamma", value));
        }
        partial void OnSaturationChanged(double value)
        {
            if (!_isLoading)
                _paramUpdateSubject.OnNext(("Saturation", value));
        }
        partial void OnSharpnessChanged(double value)
        {
            if (!_isLoading)
                _paramUpdateSubject.OnNext(("Sharpness", value));
        }
        partial void OnGainChanged(double value)
        {
            if (!_isLoading)
                _paramUpdateSubject.OnNext(("Gain", value));
        }
        #endregion
        #region 命令 (使用 [RelayCommand] 自动生成 ICommand 属性)
        
        #endregion
        #region 参数读取与保存
        /// <summary>
        /// 从相机读取当前所有参数设置
        /// </summary>
        private void LoadCurrentSettings()
        {
            _isLoading = true;
            try
            {
                if (_cameraService.IsConnected)
                {
                    // 从相机读取当前参数值
                    Exposure = GetParamValue("ExposureTime", 5000);
                    Contrast = GetParamValue("Contrast", 50);
                    Brightness = GetParamValue("Brightness", 50);
                    Gamma = GetParamValue("Gamma", 1.0);
                    Saturation = GetParamValue("Saturation", 50);
                    Sharpness = GetParamValue("Sharpness", 50);
                    Gain = GetParamValue("Gain", 0);

                    IsConnected = _cameraService.IsConnected;
                    ConnectionStatus = IsConnected ? "已连接" : "未连接";

                    System.Diagnostics.Debug.WriteLine($"[{_cameraId}] 参数已从相机加载");
                }
                else
                {
                    // 未连接时设置默认值
                    SetDefaultValues();
                    ConnectionStatus = "未连接";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[{_cameraId}] 加载参数失败: {ex.Message}");
                SetDefaultValues();
            }
            finally
            {
                _isLoading = false;
            }
        }
        /// <summary>
        /// 安全获取参数值
        /// </summary>
        private double GetParamValue(string paramName, double defaultValue)
        {
            try
            {
                var value = _cameraService.GetParameter(paramName);
                if (value != null && double.TryParse(value.ToString(), out double result))
                {
                    return result;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[{_cameraId}] 获取参数 {paramName} 失败: {ex.Message}");
            }
            return defaultValue;
        }
        /// <summary>
        /// 设置默认参数值
        /// </summary>
        private void SetDefaultValues()
        {
            Exposure = 5000;
            Contrast = 50;
            Brightness = 50;
            Gamma = 1.0;
            Saturation = 50;
            Sharpness = 50;
            Gain = 0;
        }
        [RelayCommand]
        private async Task ConnectAsync()
        {
            // 假设 CameraId 是序列号或 IP
            bool success = await _cameraService.ConnectAsync(_cameraId);
            if (success)
            {
                LoadCurrentSettings();
            }
        }
        [RelayCommand]
        private void Disconnect()
        {
            _cameraService.Disconnect();
        }
        [RelayCommand]
        private async Task StartAcquisitionAsync()
        {
            await _cameraService.StartAcquisitionAsync();
        }
        [RelayCommand]
        private async Task StopAcquisitionAsync()
        {
            await _cameraService.StopAcquisitionAsync();
        }
        [RelayCommand]
        private void SoftwareTrigger()
        {
            _cameraService.SoftwareTrigger();
        }
        // 之前的 ApplyAsync 实现
        [RelayCommand]
        private async Task ApplyAsync()
        {
            // 强制立即应用所有参数（跳过防抖）
            await _cameraService.ApplyAllParametersAsync();
        }
        #endregion

        private void OnConnectionStateChanged(bool isConnected)
        {
            // 可以在这里更新一个 IsConnected 的绑定属性，用于控制界面按钮的启用/禁用
            if (isConnected)
            {
                LoadCurrentSettings();
            }
        }
    }
    
}