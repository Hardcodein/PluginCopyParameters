using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace PluginCopyParameters.Utils;

internal class Locator
{
    private string _path;

    public void InstallLocator(string path)
    {
        _path = path;
        AppDomain.CurrentDomain.AssemblyResolve += AssemblyResolve;
    }

    private Assembly AssemblyResolve(object sender, ResolveEventArgs args)
    {
        int commaIndex = args.Name.IndexOf(",");
        if (commaIndex < 0)
            return null;

        try
        {
            string assemblyName = args.Name.Substring(0, commaIndex);
            string assemblyPath = Path.Combine(_path, assemblyName + ".dll");
            if (File.Exists(assemblyPath))
                return Assembly.LoadFrom(assemblyPath);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
        }

        return null;
    }
}
