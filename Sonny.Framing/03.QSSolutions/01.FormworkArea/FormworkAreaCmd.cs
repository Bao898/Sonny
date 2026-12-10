// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

using System.IO;
using System.Reflection;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;
using View = Autodesk.Revit.DB.View;

namespace SonnyBIM
{
    [Transaction(TransactionMode.Manual)]
    public class FormworkAreaCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Document doc = uidoc.Document;
            string languageCode = LanguageData.GetLanguageSetting();

            string? dllFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (!string.IsNullOrEmpty(dllFolder))
            {
                AssemblyLoader.LoadAssemblies(dllFolder, "MaterialDesignThemes.Wpf.dll");
                AssemblyLoader.LoadAssemblies(dllFolder, "MaterialDesignColors.dll");
            }

            if (doc.IsFamilyDocument)
            {
                string text = BindingUtils.ChangeLanguage(languageCode,
                    "Công cụ Tính diện tích Ván khuôn không chạy được trên môi trường Family.",
                    "Formwork Area add-in cannot run in the Family environment.");
                System.Windows.MessageBox.Show(text, SonnyBIMConstraint.MessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return Result.Cancelled;
            }

            View currentView = doc.ActiveView;
            if (currentView.ViewType is ViewType.Schedule or ViewType.ColumnSchedule or ViewType.DrawingSheet)
            {
                string text = BindingUtils.ChangeLanguage(languageCode,
                    "Công cụ không chạy được trên loại View này.",
                    "This add-in cannot run on this View type.");
                System.Windows.MessageBox.Show(text, SonnyBIMConstraint.MessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return Result.Cancelled;
            }

            try
            {
                using (TransactionGroup txG = new TransactionGroup(doc))
                {
                    string txName = BindingUtils.ChangeLanguage(languageCode,
                        "Sonny BIM | Tính diện tích Ván khuôn",
                        "Sonny BIM | Calculate Formwork Area");
                    txG.Start(txName);

                    var viewModel = new FormworkAreaViewModel(uidoc);
                    if (viewModel.IsCancel) return Result.Cancelled;

                    var window = new FormworkAreaWindow(viewModel);
                    if (window.ShowDialog() != true) return Result.Cancelled;

                    var reporter = new FormworkAreaProgressReporter();
                    try
                    {
                        var service = new FormworkAreaServices(viewModel, reporter);
                        service.Execute();
                    }
                    catch (Exception ex)
                    {
                        TaskDialog.Show("Error", ex.Message);
                    }

                    txG.Assimilate();
                }

                return Result.Succeeded;
            }
            catch (Exception e)
            {
                TaskDialog.Show("Error", e.Message);
                return Result.Failed;
            }
        }
    }
}
