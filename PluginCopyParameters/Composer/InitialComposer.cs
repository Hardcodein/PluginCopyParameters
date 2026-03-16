using Autodesk.Revit.UI;
using PluginCopyParameters.Interfaces;
using PluginCopyParameters.Services;
using PluginCopyParameters.ViewModels;
using PluginCopyParameters.Views;

namespace PluginCopyParameters.Composer;

internal static class InitialComposer
{
    public static MainWindow BuildMainWindow(UIApplication application)
    {
        ICategoryProvider categoryProvider = new CategoryProvider();
        ICategoryManager categoryManager = new CategoryManager(categoryProvider, application);
        var pluginLogicViewModel = new PluginLogicViewModel(categoryProvider, application, categoryManager);
        var mainViewModel = new MainViewModel(pluginLogicViewModel);
        var window = new MainWindow { DataContext = mainViewModel };
        return window;
    }
}
