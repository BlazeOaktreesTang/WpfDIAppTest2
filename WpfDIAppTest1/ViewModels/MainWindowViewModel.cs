using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDIAppTest1.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        [ObservableProperty] private object _currentViewModel;
        private readonly IServiceProvider _sp;

        public IRelayCommand<string> NavigateCommand {  get; }
        public MainWindowViewModel(IServiceProvider sp)
        {
            _sp = sp;
            NavigateCommand = new RelayCommand<string>(Navigate);
            Navigate("Visual");
        }
        //[RelayCommand]
        private void Navigate(string dest)
        {
            CurrentViewModel = dest switch
            {
                "Home" => _sp.GetRequiredService<HomeViewModel>(),
                "Visual" => _sp.GetRequiredService<VisualViewModel>(),
                "Trend" => _sp.GetRequiredService<TrendViewModel>(),
                "AlarmLog" => _sp.GetRequiredService<AlarmLogViewModel>(),
                "Settings" => _sp.GetRequiredService<SettingsViewModel>(),
                _ => CurrentViewModel
            };
        }
    }
}
