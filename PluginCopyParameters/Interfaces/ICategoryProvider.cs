using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace PluginCopyParameters.Interfaces;

public interface ICategoryProvider
{
	IEnumerable<Element> GetAllElementsOfCategory(Document document, Category category);

	IEnumerable<Category> GetAllCategories(Document document);

	IEnumerable<string> GetAllAttributesOfCategory(Document document, Category category, bool IsType);
}
