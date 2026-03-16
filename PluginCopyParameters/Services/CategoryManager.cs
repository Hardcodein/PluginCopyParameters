using System;
using System.Linq;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using PluginCopyParameters.Interfaces;

namespace PluginCopyParameters.Services;

public class CategoryManager : ICategoryManager
{
    private readonly ICategoryProvider _categoryProvider;
    private readonly UIApplication _application;

    public CategoryManager(ICategoryProvider categoryProvider, UIApplication uiApplication)
    {
        _categoryProvider = categoryProvider;
        _application = uiApplication;
    }

    public bool CopyParamentrInCategoryInstance(Category category, string parameterTo, string parameterIn)
    {
        var document = _application.ActiveUIDocument.Document;
        var elements = _categoryProvider
            .GetAllElementsOfCategory(document, category)
            .Where(x => x.LookupParameter(parameterTo) != null && x.LookupParameter(parameterIn) != null)
            .ToList();

        using var transaction = new Transaction(document, "Изменение параметров");
        try
        {
            transaction.Start();
            foreach (Element element in elements)
            {
                Parameter from = element.LookupParameter(parameterTo);
                Parameter to = element.LookupParameter(parameterIn);
                to.Set(from.AsValueString());
            }
            transaction.Commit();
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            return false;
        }
    }

    public bool CopyParamentrInCategoryType(Category category, string parameterTo, string parameterIn)
    {
        var document = _application.ActiveUIDocument.Document;
        var typeElements = new FilteredElementCollector(document)
            .WhereElementIsElementType()
            .Where(x => x.Category != null && x.Category.Id == category.Id)
            .Where(x => x.LookupParameter(parameterTo) != null && x.LookupParameter(parameterIn) != null)
            .ToList();

        if (!typeElements.Any())
            return false;

        using var transaction = new Transaction(document, "Изменение параметров");
        try
        {
            transaction.Start();
            foreach (Element element in typeElements)
            {
                Parameter from = element.LookupParameter(parameterTo);
                Parameter to = element.LookupParameter(parameterIn);
                to.Set(from.AsValueString());
            }
            transaction.Commit();
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            return false;
        }
    }
}
