// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

using System.Windows;
using System.Windows.Forms.VisualStyles;
using Autodesk.Revit.UI;
using Sonny.Application.Domain.Services;
using MessageBox = System.Windows.MessageBox;

namespace SonnyBIM;

public class AutoJoinServices
{
    private readonly Document _doc;
    private readonly UIDocument _uiDoc;
    private readonly IProgressReporter _reporter;

    private readonly AutoJoinViewModel _viewModel;
    private TransactionGroup _transG;
    private Transaction trans;
    string languageCode = LanguageData.GetLanguageSetting();

    public AutoJoinServices(AutoJoinViewModel viewModel, IProgressReporter reporter)
    {
        _viewModel = viewModel;
        _doc = viewModel.Doc;
        _uiDoc = viewModel.UiDoc;
        _reporter = reporter;
        _transG = new TransactionGroup(_viewModel.Doc);
        trans = new Transaction(_viewModel.Doc);

    }

    public void Execute()
    {
        if (!trans.HasStarted()) {
            trans.Start("Auto Join");
        }
        FailureHandlingOptions failOpt = null;

        // Cái này sẽ xóa warning và không chạy lệnh, chỉ dùng cho AutoJoin
        WarningResolveFailure resolveWarning = new WarningResolveFailure();

        // Cái này sẽ tạo ra warning và cho phép chạy tiếp lệnh
        WarningDeleteWarning deleteWarning = new WarningDeleteWarning();

        if (_viewModel.IsUnjoin || _viewModel.IsAcceptWarning) {
            failOpt = trans.GetFailureHandlingOptions();
            failOpt.SetFailuresPreprocessor(deleteWarning);
            trans.SetFailureHandlingOptions(failOpt);
        }
        else {
            failOpt = trans.GetFailureHandlingOptions();
            failOpt.SetFailuresPreprocessor(resolveWarning);
            trans.SetFailureHandlingOptions(failOpt);
        }

        // Đối tượng được chọn bị cắt bởi những đối tượng khác
        if (_viewModel.IsCutSeletedElements) {
            List<Element> selectedElements = _uiDoc.Selection.GetElementIds().Select(elementId => _doc.GetElement(elementId))
                .Where(elementId => elementId.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED) != null
                                    && elementId.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED).AsDouble() > 0)
                .ToList();

            if (!selectedElements.Any()) {
                string text = BindingUtils.ChangeLanguage(languageCode,
                    "Không có đối tượng nào đang được chọn ",
                    "No element is selected "
                );

                MessageBox.Show(text,
                    SonnyBIMConstraint.MessageBoxCaption,
                    MessageBoxButton.OK, MessageBoxImage.Stop);

                if (trans.HasStarted()) {
                    _reporter.Close();
                    trans.RollBack(failOpt);
                }
                return;
            }
            else {

                // elDuocChonBiCat - selectedEl
                foreach (Element elDuocChonBiCat in selectedElements) {

                    // unionSolidBiCat - selectedSolid
                    Solid unionSolidBiCat = elDuocChonBiCat.GetSolidMax();

                    if (trans.HasStarted()) {
                        // dsElKhacCat - nearbyElements
                        List<Element> dsElKhacCat = elDuocChonBiCat.GetElementsBoundingBoxIntersect(_doc, true).ToList();

                        // elKhacCat - cutterEl
                        foreach (var elKhacCat in dsElKhacCat) {
                            if (unionSolidBiCat == null) {
                                elKhacCat.AutoJoin(elDuocChonBiCat);
                            }
                            else {
                                // unionSolidKhacCat - cutterSolid
                                Solid unionSolidKhacCat = elKhacCat.GetSolidMax();
                                try {
                                    bool check = unionSolidBiCat.CheckSolidIntersectSolid(unionSolidKhacCat);
                                    if (check) {
                                        elKhacCat.AutoJoin(elDuocChonBiCat);
                                    }
                                }
                                catch (Exception ) {
                                    elKhacCat.AutoJoin(elDuocChonBiCat);
                                }
                            }
                        }
                    }
                    else {
                        break;
                    }
                }
            }
        }

        // Đối tượng được chọn cắt những đối tượng khác
        else if (_viewModel.IsCutOtherElements) {
            List<Element> selectedElements = _uiDoc.Selection.GetElementIds().Select(elementId => _doc.GetElement(elementId))
                .Where(elementId => elementId.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED) != null
                                    && elementId.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED).AsDouble() > 0)
                .ToList();

            if (!selectedElements.Any()) {
                string text = BindingUtils.ChangeLanguage(languageCode,
                    "Không có đối tượng nào đang được chọn ",
                    "No element is selected "
                );

                MessageBox.Show(text,
                    SonnyBIMConstraint.MessageBoxCaption,
                    MessageBoxButton.OK, MessageBoxImage.Stop);

                if (trans.HasStarted()) {
                    _reporter.Close();
                    trans.RollBack(failOpt);
                }
                return;
            }
            else {
                // elDuocChonCat - selectedElCutter
                foreach (Element elDuocChonCat in selectedElements) {
                    // unionSolidCat - selectedSolid
                    Solid unionSolidCat = elDuocChonCat.GetSolidMax();
                    if (trans.HasStarted()) {
                        // dsElKhacBiCat - nearbyElements
                        List<Element> dsElKhacBiCat = elDuocChonCat.GetElementsBoundingBoxIntersect(_doc, true).ToList();

                        // elKhacBiCat - cutEl
                        foreach (Element elKhacBiCat in dsElKhacBiCat) {
                            if (unionSolidCat == null) {
                                elDuocChonCat.AutoJoin(elKhacBiCat);
                            }
                            else {
                                // unionSolidKhacBiCat - cutSolid
                                Solid unionSolidKhacBiCat = elKhacBiCat.GetSolidMax();
                                try {
                                    bool check = unionSolidKhacBiCat.CheckSolidIntersectSolid(unionSolidCat);
                                    if (check) {
                                        elDuocChonCat.AutoJoin(elKhacBiCat);
                                    }
                                }
                                catch (Exception) {
                                    elDuocChonCat.AutoJoin(elKhacBiCat);
                                }
                            }
                        }
                    }
                    else {
                        break;
                    }
                }
            }
        }

        else {
            /* Phạm vi đối tượng chạy Join được xét Ưu tiên là những đối tượng trên View
             * hoặc những đối tượng được chọn trước và có Volume > 0
             */

            #region Lấy về những đối tượng để xét ưu tiên

            List<ElementId> idXetUuTien = new List<ElementId>();
            List<Element> selectedElements = _uiDoc.Selection.GetElementIds().Select(eleId => _doc.GetElement(eleId))
                .Where(e => e.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED) != null
                            && e.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED).AsDouble() > 0).ToList();

            if (selectedElements.Any()) {
                idXetUuTien = selectedElements.Select( element => element.Id ).ToList();
            }
            else {
                idXetUuTien = new FilteredElementCollector(_doc, _doc.ActiveView.Id)
                    .WhereElementIsNotElementType()
                    .Where(element => element.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED) != null
                                      && element.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED).AsDouble() > 0)
                    .Select(element => element.Id).ToList();
            }

            #endregion Lấy về những đối tượng để xét ưu tiên

            if (!idXetUuTien.Any()) {
                trans.RollBack(failOpt);
                return;
            }

            foreach (var rule in _viewModel.AllRules) {
                #region Lấy về tất cả element ưu tiên của rule

                List<Element> eleUuTien = new List<Element>();
                FilteredElementCollector collector = new FilteredElementCollector(_doc, idXetUuTien);

                if (rule.PriorityCategoryId.Equals(AllJoinCategory.StructuralFloorCategoryId)) {
                    eleUuTien = collector.OfClass(typeof(Floor))
                        .Where(w =>
                        {
                            Parameter p = w.get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
                            if (p == null) {
                                return false; }
                            return p.AsInteger() == 1;
                        }).ToList();
                }
                else if (rule.PriorityCategoryId.Equals(AllJoinCategory.ArchitecturalFloorCategoryId)) {
                    if (eleUuTien is Floor) {
                        eleUuTien = collector.OfClass(typeof(Floor))
                            .Where(w =>
                            {
                                Parameter p = w.get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
                                if (p == null) {
                                    return false; }
                                return p.AsInteger() == 0;
                            }).ToList();
                    }
                    else {
                        eleUuTien = collector.WhereElementIsNotElementType()
                            .Where(element =>
                            {
                                if (element.Category?.Name == null) {
                                    return false;
                                }
                                return element.Category.Id.GetValue().Equals(-2000032);
                            }).ToList();
                    }
                }
                else if (rule.PriorityCategoryId.Equals(AllJoinCategory.StructuralWallCategoryId)) {
                    eleUuTien = collector.OfClass(typeof(Wall))
                        .Where(w =>
                        {
                            Parameter p = w.get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
                            if (p == null) {
                                return false;
                            }
                            return p.AsInteger() == 1;
                        }).ToList();
                }
                else if (rule.PriorityCategoryId.Equals(AllJoinCategory.ArchitecturalWallCategoryId)) {
                    if (eleUuTien is Wall) {
                        eleUuTien = collector.OfClass(typeof(Wall))
                            .Where(w =>
                            {
                                Parameter p = w.get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
                                if (p == null) {
                                    return false; }
                                return p.AsInteger() == 0;
                            }).ToList();
                    }
                    else {
                        eleUuTien = collector.WhereElementIsNotElementType()
                            .Where(element =>
                            {
                                if (element.Category?.Name == null) {
                                    return false; }
                                return element.Category.Id.GetValue().Equals(-2000011);
                            }).ToList();
                    }
                }
                else {
                    eleUuTien = collector.WhereElementIsNotElementType()
                        .Where(element =>
                        {
                            if (element.Category?.Name == null) {
                                return false;
                            }
                            return element.Category.Id.GetValue().Equals(rule.PriorityCategoryId);
                        }).ToList();
                }

                #endregion Lấy về tất cả element ưu tiên của rule


                #region Lấy về tất cả elements không ưu tiên có trong view của rule

                List<ElementId> eleBiCat = new List<ElementId>();
                FilteredElementCollector collector2 = new FilteredElementCollector(_doc, _doc.ActiveView.Id)
                                                        .WhereElementIsNotElementType();

                if (rule.JoinWithCategoryId.Equals(AllJoinCategory.AllCategoryId)) {
                    eleBiCat = collector2.Where(element =>
                    {
                        if (element?.Id == ElementId.InvalidElementId) {
                            return false; }
                        Parameter p = element.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
                        if (p == null) {
                            return false; }
                        return p.AsDouble() > 0;
                    } ).Select(e => e.Id).ToList();
                }

                else if (rule.JoinWithCategoryId.Equals(AllJoinCategory.StructuralFloorCategoryId)) {
                    eleBiCat = collector2.OfClass(typeof(Floor))
                        .Where(element =>
                        {
                            Parameter p = element.get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
                            if (p == null) {
                                return false; }
                            return p.AsInteger() == 1;
                        } ).Select(e => e.Id).ToList();
                }

                else if (rule.JoinWithCategoryId.Equals(AllJoinCategory.ArchitecturalFloorCategoryId)) {
                    if (eleBiCat is Floor) {
                        eleBiCat = collector2.OfClass(typeof(Floor))
                            .Where(element =>
                            {
                                Parameter p = element.get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
                                if (p == null) {
                                    return false; }
                                return p.AsInteger() == 0;
                            } ).Select(e => e.Id).ToList();
                    }
                    else {
                        eleBiCat = collector2.Where(element =>
                        {
                            if (element?.Id == ElementId.InvalidElementId) {
                                return false; }
                            Parameter p = element.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
                            if (p == null || p.AsDouble() < 0) {
                                return false; }
                            if (element.Category?.Name == null) {
                                return false; }
                            return element.Category.Id.GetValue().Equals(-2000032);
                        } ).Select(e => e.Id).ToList();
                    }
                }

                else if (rule.JoinWithCategoryId.Equals(AllJoinCategory.StructuralWallCategoryId)) {
                    eleBiCat = collector2.OfClass(typeof(Wall))
                        .Where(element =>
                        {
                            Parameter p = element.get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
                            if (p == null) {
                                return false; }
                            return p.AsInteger() == 1;
                        }).Select(e => e.Id).ToList();
                }

                else if (rule.JoinWithCategoryId.Equals(AllJoinCategory.ArchitecturalWallCategoryId)) {
                    if (eleBiCat is Wall) {
                        eleBiCat = collector2.OfClass(typeof(Wall))
                            .Where(element =>
                            {
                                Parameter p = element.get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
                                if (p == null) {
                                    return false; }
                                return p.AsInteger() == 0;
                            }).Select(e => e.Id).ToList();
                    }
                    else {
                        eleBiCat = collector2.Where(element =>
                        {
                            if (element?.Id == ElementId.InvalidElementId) {
                                return false; }
                            Parameter p = element.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);

                            if (p == null || p.AsDouble() < 0) {
                                return false; }
                            if (element.Category?.Name == null) {
                                return false; }
                            return element.Category.Id.GetValue().Equals(-2000011);
                        }).Select(e => e.Id).ToList();
                    }
                }

                else {
                    eleBiCat = collector2.Where(element =>
                    {
                        if (element?.Id == ElementId.InvalidElementId) {
                            return false; }
                        Parameter p = element.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
                        if (p == null || p.AsDouble() < 0) {
                            return false; }
                        if (element.Category?.Name == null) {
                            return false; }
                        return element.Category.Id.GetValue().Equals(rule.JoinWithCategoryId);
                    }).Select(e => e.Id).ToList();
                }
                #endregion Lấy về tất cả elements không ưu tiên có trong view của rule

                if (!eleUuTien.Any() || !eleBiCat.Any()) {
                    continue; }

                foreach (Element uuTien in eleUuTien) {
                    Solid solidUuTien = uuTien.GetSolidMax();
                    if (trans.HasStarted()) {
                        if (_viewModel.IsUnjoin) {
                            string.Concat("Sonny BIM | Unjoin");
                        }
                        else {
                            string.Concat("Sonny BIM | Unjoin");
                        }

                        List<Element> dsBiCatGiaoBbox = uuTien.GetElementsBoundingBoxIntersect(_doc, false,
                            true, eleBiCat).ToList();
                        foreach (var biCat in dsBiCatGiaoBbox) {
                            if (solidUuTien == null) {
                                uuTien.AutoJoin(biCat,!_viewModel.IsUnjoin, rule.IsReverse);
                            }
                            else {
                                Solid solidBiCat = biCat.GetSolidMax();
                                try {
                                    bool check = solidBiCat.CheckSolidIntersectSolid(solidUuTien);
                                    if (check) {
                                        uuTien.AutoJoin(biCat, !_viewModel.IsUnjoin, rule.IsReverse);
                                    }
                                }
                                catch (Exception ) {
                                    uuTien.AutoJoin(biCat, !_viewModel.IsUnjoin, rule.IsReverse);
                                }
                            }
                        }
                    }
                    else {
                        break;
                    }
                }
            }
        }

        if (trans.HasStarted()) {
            _reporter.Close();
            trans.Commit(failOpt);

            if (resolveWarning.FailingElementIds.Any()) {
                _uiDoc.Selection.SetElementIds(resolveWarning.FailingElementIds);
                string text = BindingUtils.ChangeLanguage(languageCode,
                    "Check lại các đối tượng đang được chọn!",
                    "Check the currently selected elements!");

                System.Windows.Forms.MessageBox.Show(text,
                    SonnyBIMConstraint.MessageBoxCaption, MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else {
                if (_viewModel.AllRules.Any()) {
                    string text = BindingUtils.ChangeLanguage(languageCode,
                        "Auto Join thành công! ",
                        "Auto Join successfully! ");

                    System.Windows.Forms.MessageBox.Show(text,
                        SonnyBIMConstraint.MessageBoxCaption, MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }
    }

}
