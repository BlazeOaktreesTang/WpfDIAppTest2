using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfDIAppTest1.Services;
using WpfDIAppTest1.ViewModels;

namespace WpfDIAppTest1.Views
{
    /// <summary>
    /// Interaction logic for CameraSetting.xaml
    /// </summary>
    public partial class CameraSettingView : UserControl
    {
        public CameraSettingView()
        {
            InitializeComponent();
            var serviceProvider = App.ServiceProvider;

            // 假设你在 XAML 中这样写：<local:CameraSettingView Tag="Cam_001" />
            string cameraId = this.Tag as string ?? "Cam_001";

            // 从容器获取底层服务
            var cameraService = serviceProvider.GetKeyedService<ICameraService>(cameraId);
            var configService = serviceProvider.GetRequiredService<ICameraConfigService>();

            // 自己实例化 ViewModel 并赋值给 DataContext
            this.DataContext = new CameraSettingViewModel(cameraService, configService, cameraId);
        }
    }
}
