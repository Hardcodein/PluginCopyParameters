using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PluginCopyParameters.Interfaces;

namespace PluginCopyParameters.ViewModels;

public partial class PluginLogicViewModel : ObservableObject
{
    private readonly ICategoryProvider _categoryProvider;
    private readonly ICategoryManager _categoryManager;
    private readonly UIApplication _uiApplication;
    private IEnumerable<Category> _categories = Array.Empty<Category>();

    [ObservableProperty]
    private IEnumerable<string> _categoryNamesSet = Array.Empty<string>();

    [ObservableProperty]
    private IEnumerable<string> _attributesCategory = Array.Empty<string>();

    [ObservableProperty]
    private string _selectedCategoryName = string.Empty;

    [ObservableProperty]
    private string _selectedAttributeNameTo = string.Empty;

    [ObservableProperty]
    private string _selectedAttributeNameIn = string.Empty;

    [ObservableProperty]
    private bool _isCategoryType = false;

    public PluginLogicViewModel(ICategoryProvider categoryProvider, UIApplication application, ICategoryManager categoryManager)
    {
        _categoryProvider = categoryProvider;
        _uiApplication = application;
        _categoryManager = categoryManager;

        _categories = _categoryProvider
            .GetAllCategories(_uiApplication.ActiveUIDocument.Document)
            .Where(x => x != null);

        CategoryNamesSet = _categories
            .Select(c => c.Name)
            .Distinct()
            .OrderBy(x => x);
    }

    [RelayCommand]
    private void ChangeSelectedCategory()
    {
        if (string.IsNullOrEmpty(SelectedCategoryName))
            return;

        Category category = _categories.FirstOrDefault(x => x.Name == SelectedCategoryName);
        var attributes = _categoryProvider
            .GetAllAttributesOfCategory(_uiApplication.ActiveUIDocument.Document, category, IsCategoryType)
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        if (!attributes.Any())
        {
            SelectedCategoryName = string.Empty;
            MessageBox.Show("Нет экземпляров данной категории");
            return;
        }

        AttributesCategory = attributes;
    }

    [RelayCommand]
    private void CopyValueParameters()
    {
        if (string.IsNullOrEmpty(SelectedAttributeNameTo) ||
            string.IsNullOrEmpty(SelectedAttributeNameIn) ||
            string.IsNullOrEmpty(SelectedCategoryName))
            return;

        Category category = _categories.FirstOrDefault(x => x.Name == SelectedCategoryName);
        bool success = IsCategoryType
            ? _categoryManager.CopyParamentrInCategoryType(category, SelectedAttributeNameTo, SelectedAttributeNameIn)
            : _categoryManager.CopyParamentrInCategoryInstance(category, SelectedAttributeNameTo, SelectedAttributeNameIn);

        MessageBox.Show(success ? "Копирование выполнено" : "Ошибка копирования");
    }

    [RelayCommand]
    private void ChangeIsTypeValue() => IsCategoryType = true;

    [RelayCommand]
    private void ChangeIsNotTypeValue() => IsCategoryType = false;
}
