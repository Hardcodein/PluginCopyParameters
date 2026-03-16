using CommunityToolkit.Mvvm.ComponentModel;

namespace PluginCopyParameters.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private PluginLogicViewModel _pluginLogicViewModel;

    public MainViewModel(PluginLogicViewModel pluginLogicViewModel)
    {
        _pluginLogicViewModel = pluginLogicViewModel;
    }
}
