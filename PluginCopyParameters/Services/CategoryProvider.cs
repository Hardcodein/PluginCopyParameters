using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using PluginCopyParameters.Interfaces;

namespace PluginCopyParameters.Services;

public class CategoryProvider : ICategoryProvider
{
    public IEnumerable<Element> GetAllElementsOfCategory(Document document, Category category)
    {
        return new FilteredElementCollector(document)
            .OfCategory((BuiltInCategory)category.Id.IntegerValue)
            .WhereElementIsNotElementType()
            .ToList();
    }

    public IEnumerable<Category> GetAllCategories(Document document)
    {
        return new FilteredElementCollector(document)
            .WhereElementIsElementType()
            .Select(x => x.Category)
            .Where(c => c != null)
            .ToList();
    }

    public IEnumerable<string> GetAllAttributesOfCategory(Document document, Category category, bool isType)
    {
        var collector = new FilteredElementCollector(document);
        Element element = isType
            ? collector.WhereElementIsElementType().FirstOrDefault(x => x.Category != null && x.Category.Id == category.Id)
            : collector.WhereElementIsNotElementType().FirstOrDefault(x => x.Category != null && x.Category.Id == category.Id);

        if (element == null)
            return Enumerable.Empty<string>();

        return element.Parameters
            .Cast<Parameter>()
            .Select(p => p.Definition.Name)
            .ToList();
    }
}
