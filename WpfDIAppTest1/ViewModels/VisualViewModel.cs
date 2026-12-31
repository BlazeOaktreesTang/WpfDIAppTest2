using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfDIAppTest1.Models;
using WpfDIAppTest1.Services;

namespace WpfDIAppTest1.ViewModels
{
    public partial class VisualViewModel : ObservableObject
    {
        
        private readonly DispatcherTimer _clockTimer;
        public CameraSettingViewModel Camera1Settings { get; }
        public CameraSettingViewModel Camera2Settings { get; }
        public VisualViewModel(ICameraService cam1Service, ICameraService cam2Service)
        {

            Camera1Settings = new CameraSettingViewModel(cam1Service,"Camera1");
            Camera2Settings = new CameraSettingViewModel(cam2Service, "Camera2");
            _clockTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _clockTimer.Tick += (s, e) => CurrentTime = DateTime.Now.ToString("HH:mm:ss");
            _clockTimer.Start();
        }

        #region 图像绑定属性

        [ObservableProperty]
        private BitmapSource? _camera1OriginalFrame;

        [ObservableProperty]
        private BitmapSource? _camera1ProcessedFrame;

        [ObservableProperty]
        private BitmapSource? _camera2OriginalFrame;

        [ObservableProperty]
        private BitmapSource? _camera2ProcessedFrame;

        #endregion

        #region 状态属性

        [ObservableProperty]
        private Brush _cam1StatusBrush = Brushes.Gray;

        [ObservableProperty]
        private Brush _cam2StatusBrush = Brushes.Gray;

        [ObservableProperty]
        private double _fps;

        [ObservableProperty]
        private int _frameCount;

        [ObservableProperty]
        private string _statusMessage = "等待连接相机...";

        [ObservableProperty]
        private string _currentTime = DateTime.Now.ToString("HH:mm:ss");

        #endregion

        #region 图像处理（跨线程安全更新）

        /// <summary>
        /// 相机帧回调（SDK 线程触发，必须切到 UI 线程更新 BitmapSource）
        /// </summary>
        private void OnCamera1FrameReceived(ImageFrame frame)
        {
            // 假设你有一个把 byte[] 转成 BitmapSource 的工具类
            //var bitmap = ImageConverter.ToBitmapSource(frame);

            // 跨线程更新 UI
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                //Camera1OriginalFrame = bitmap;
                FrameCount++;

                // 调用视觉算法
                //var processed = VisionAlgorithm.Process(bitmap);
                //Camera1ProcessedFrame = processed;
            });
        }

        #endregion

        #region 命令

        [RelayCommand]
        private void Start()
        {
            //_ = _camera1?.StartAcquisitionAsync();
            //_ = _camera2?.StartAcquisitionAsync();
            //StatusMessage = "采集已启动";
        }

        [RelayCommand]
        private void Stop()
        {
            //_ = _camera1?.StopAcquisitionAsync();
            //_ = _camera2?.StopAcquisitionAsync();
            //StatusMessage = "采集已停止";
        }

        [RelayCommand]
        private void Trigger()
        {
            //_camera1?.SoftwareTrigger();
            //_camera2?.SoftwareTrigger();
        }

        [RelayCommand]
        private void SaveImage()
        {
            // 把 Camera1OriginalFrame / ProcessedFrame 保存到磁盘
        }

        #endregion
    }
}