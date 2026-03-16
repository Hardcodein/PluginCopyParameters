using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using PluginCopyParameters.Utils;

namespace PluginCopyParameters.Hooks;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class MainHook : IExternalCommand
{
    public byte[] TooltipImage => null;
    public string Uid => Constants.PluginId;
    public string Name => Constants.PluginPresentName;
    public string Tooltip => Constants.PluginToolTip;
    public string Description => Constants.PluginDescription;
    public static Version Version => new(1, 0);
    public int Product => 4132;

    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        // Устанавливаем резолвер ПЕРВЫМ — до любого кода с внешними DLL
        string pluginDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        new Locator().InstallLocator(pluginDir);

        return ExecuteCore(commandData);
    }

    // NoInlining запрещает JIT компилировать этот метод раньше времени —
    // к моменту его компиляции Locator уже установлен
    [MethodImpl(MethodImplOptions.NoInlining)]
    private Result ExecuteCore(ExternalCommandData commandData)
    {
        try
        {
            var application = (UIApplication)commandData.Application;
            var window = Composer.InitialComposer.BuildMainWindow(application);
            window.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        return Result.Succeeded;
    }
}
