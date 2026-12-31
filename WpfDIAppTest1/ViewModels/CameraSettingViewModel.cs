using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading.Tasks;
using WpfDIAppTest1.Services;

namespace WpfDIAppTest1.ViewModels
{

    public partial class CameraSettingViewModel : ObservableObject
    {
        private readonly ICameraService _cameraService;
        private readonly string _cameraId;
        // 用于参数防抖的 Subject，避免高频调用相机 SDK
        private readonly Subject<(string ParamName, double Value)> _paramUpdateSubject;
        // 通过构造函数注入相机服务（由 DI 容器自动解析）
        public CameraSettingViewModel(ICameraService cameraService, string cameraId)
        {
            _cameraService = cameraService;
            // 初始化防抖管道：参数改变后 300ms 内没有再次改变，才真正下发给相机
            _paramUpdateSubject = new Subject<(string, double)>();
            _paramUpdateSubject
                .Throttle(TimeSpan.FromMilliseconds(300))
                .ObserveOn(System.Reactive.Concurrency.DispatcherScheduler.Current)
                .Subscribe(tuple =>
                {
                    // 调用底层 SDK 下发参数
                    _cameraService.SetParameter(tuple.ParamName, tuple.Value);
                });
            _cameraId = cameraId;
            LoadCurrentSettings();
        }
        private void LoadCurrentSettings()
        {
            // 示例：从 _cameraService 读取当前曝光值
            // Exposure = _cameraService.GetExposure();
            System.Diagnostics.Debug.WriteLine($"[{_cameraId}] 设置界面已初始化");
        }
        #region 绑定属性 (使用 [ObservableProperty] 自动生成公共属性和通知逻辑)
        [ObservableProperty]
        private double _exposure;
        [ObservableProperty]
        private double _contrast;
        [ObservableProperty]
        private double _gamma;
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
        #endregion
        #region 属性变更钩子 (利用源生成器的 partial 方法实现防抖)
        // 当 Exposure 属性改变时，自动触发此方法
        partial void OnExposureChanged(double value)
        {
            _paramUpdateSubject.OnNext(("Exposure", value));
        }
        partial void OnContrastChanged(double value)
        {
            _paramUpdateSubject.OnNext(("Contrast", value));
        }
        partial void OnBrightnessChanged(double value)
        {
            _paramUpdateSubject.OnNext(("Brightness", value));
        }
        // 其他需要防抖的参数同理...
        #endregion
        #region 命令 (使用 [RelayCommand] 自动生成 ICommand 属性)
        // 生成 SetDefaultCommand
        [RelayCommand]
        private void CameraOpen()
        {
            
        }
        // 生成 ApplyCommand (异步命令，防止执行期间 UI 阻塞或重复点击)
        [RelayCommand]
        private async Task ApplyAsync()
        {
            // 强制立即应用所有参数（跳过防抖）
            await _cameraService.ApplyAllParametersAsync();

        }
        [RelayCommand]
        private void CameraClose()
        {
            
        }
        private void CameraSet()
        {
            Exposure = 5000;
            Contrast = 50;
            Brightness = 50;
            // ... 恢复其他默认值
        }
        private void CameraSave()
        {
            
        }
        #endregion
    }

}
