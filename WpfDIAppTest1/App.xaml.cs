using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using WpfDIAppTest1.Models;
using WpfDIAppTest1.ViewModels;
using WpfDIAppTest1.Views;
using WpfDIAppTest1.Services;

namespace WpfDIAppTest1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var services = new ServiceCollection();
            services.AddSingleton<MainWindow>();
            services.AddSingleton<MainWindowViewModel>();
            services.AddTransient<HomeViewModel>();
            //services.AddTransient<VisualViewModel>();
            services.AddTransient<TrendViewModel>();
            services.AddTransient<AlarmLogViewModel>();
            services.AddTransient<SettingsViewModel>();
            services.AddTransient<CameraSettingView>();
            services.AddTransient<CameraSettingViewModel>();
            services.AddSingleton<ICameraFactory, CameraFactory>();
            services.AddSingleton<VisualViewModel>(sp =>
            {
                var factory = sp.GetRequiredService<ICameraFactory>();
                var cam1 = factory.CreateCamera("camera1");
                var cam2 = factory.CreateCamera("camera2");
                return new VisualViewModel(cam1, cam2);
            });
            
            ServiceProvider = services.BuildServiceProvider();
            var window = ServiceProvider.GetRequiredService<MainWindow>();
            window.Show();
        }
    }

}
