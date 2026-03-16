using Autodesk.Revit.DB;

namespace PluginCopyParameters.Interfaces;

public interface ICategoryManager
{
	bool CopyParamentrInCategoryInstance(Category category, string ParametrTo, string ParametrIn);

	bool CopyParamentrInCategoryType(Category category, string ParametrTo, string ParametrIn);
}
