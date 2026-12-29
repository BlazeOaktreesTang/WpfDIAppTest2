using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using WpfDIAppTest1.ViewModels;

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
            services.AddTransient<VisualViewModel>();
            services.AddTransient<TrendViewModel>();
            services.AddTransient<AlarmLogViewModel>();
            services.AddTransient<SettingsViewModel>();
            ServiceProvider = services.BuildServiceProvider();
            var window = ServiceProvider.GetRequiredService<MainWindow>();
            window.Show();
        }
    }

}
