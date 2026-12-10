// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

using System.Windows;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using Sonny.Application.Domain.Services;
using Sonny.RevitExtensions.Extensions.GeometryObjects.Faces;
using Sonny.RevitExtensions.Extensions.GeometryObjects.Solids;
using OperationCanceledException = Autodesk.Revit.Exceptions.OperationCanceledException;

namespace SonnyBIM
{
    public class FormworkAreaServices
    {
        private const double TenMillimetersInFeet = 10.0 / 304.8;

        private readonly Document _doc;
        private readonly UIDocument _uiDoc;
        private readonly IProgressReporter _reporter;
        private readonly FormworkAreaViewModel _viewModel;
        private readonly string _languageCode;

        private sealed class ElementCalcResult
        {
            public FormworkElementType ResolvedType { get; set; }
            public bool IsPartElement { get; set; }
            public double SideArea { get; set; }
            public double BottomArea { get; set; }
            public double TopInclinedArea { get; set; }
            public double SubFoundation { get; set; }
            public double SubBeam { get; set; }
            public double SubColumn { get; set; }
            public double SubWall { get; set; }
            public double SubFloor { get; set; }
            public double SubGeneric { get; set; }
            public bool HasGeometryError { get; set; }

            public double TotalOrigin => SideArea + BottomArea + TopInclinedArea;
            public double TotalDeduction => SubFoundation + SubBeam + SubColumn + SubWall + SubFloor + SubGeneric;
            public double NetArea => Math.Max(0.0, TotalOrigin - TotalDeduction);
        }

        public FormworkAreaServices(FormworkAreaViewModel viewModel, IProgressReporter reporter)
        {
            _viewModel = viewModel;
            _doc = viewModel.Doc;
            _uiDoc = viewModel.UiDoc;
            _reporter = reporter;
            _languageCode = LanguageData.GetLanguageSetting();
        }

        public void Execute()
        {
            List<Element> targetElements = ResolveTargetElements();
            if (targetElements.Count == 0)
            {
                if (_viewModel.IsTinhFwCauThang)
                {
                    string msg = BindingUtils.ChangeLanguage(_languageCode,
                        "Cần chọn trước Cầu thang trước khi chạy lệnh!",
                        "Please pre-select Stairs before running the command in Stair mode!");
                    System.Windows.MessageBox.Show(msg, SonnyBIMConstraint.MessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                }
                return;
            }

            string progressTitle = BindingUtils.ChangeLanguage(_languageCode,
                "Đang tính diện tích Ván khuôn...",
                "Calculating Formwork Area...");

            _reporter.Show(progressTitle);

            int succeeded = 0;
            int shapesCreated = 0;
            double totalNetAreaSqFeet = 0.0;
            var errorElementIds = new List<ElementId>();

            try
            {
                Options options = FormworkGeometryHelper.CreateFineGeometryOptions();

                using (Transaction trans = new Transaction(_doc, "Calculate Formwork Area"))
                {
                    trans.Start();

                    int total = targetElements.Count;
                    int current = 0;

                    foreach (Element element in targetElements)
                    {
                        current++;
                        _reporter.Update(current, total);

                        if (!AllFormwork.IsFormworkEnabledSelf(element))
                            continue;

                        bool isPartElement = AllFormwork.IsCategory(element, BuiltInCategory.OST_Parts);
                        FormworkElementType? resolvedType = AllFormwork.ResolveElementType(element, _viewModel.IsTinhFwCauThang);
                        if (!resolvedType.HasValue) continue;

                        Solid? hostSolid = FormworkGeometryHelper.GetUnifiedSolid(element, options);
                        if (hostSolid == null) continue;

                        bool isPartMode = isPartElement || _viewModel.IsCalculateForPart;
                        List<Element> neighbors = FormworkGeometryHelper.GetNeighborElements(
                            _doc,
                            _doc.ActiveView,
                            element,
                            _viewModel.IsCurrentSelectionScope,
                            _viewModel.CurrentSelectionIds,
                            isPartMode);

                        try
                        {
                            if (_viewModel.IsCalculate)
                            {
                                var result = new ElementCalcResult
                                {
                                    ResolvedType = resolvedType.Value,
                                    IsPartElement = isPartElement
                                };

                                CalculateForType(hostSolid, neighbors, resolvedType.Value, options, isPartMode, result);
                                WriteParameters(element, result);

                                totalNetAreaSqFeet += result.NetArea;
                                succeeded++;

                                if (result.HasGeometryError)
                                    errorElementIds.Add(element.Id);
                            }

                            if (_viewModel.IsCreateDirecShape)
                            {
                                int created = FormworkShapeHelper.CreateFormworkShapes(
                                    _doc,
                                    element,
                                    hostSolid,
                                    resolvedType.Value,
                                    isPartElement,
                                    isPartMode,
                                    neighbors,
                                    _viewModel,
                                    options);
                                shapesCreated += created;

                                if (!_viewModel.IsCalculate)
                                    succeeded++;
                            }
                        }
                        catch
                        {
                            errorElementIds.Add(element.Id);
                        }
                    }

                    if (_viewModel.IsCreateDirecShape && shapesCreated > 0)
                    {
                        FormworkShapeHelper.EnsureShapeCategoryVisible(_doc);
                    }

                    trans.Commit();
                }
            }
            finally
            {
                _reporter.Close();
            }

            double totalSqMeters = Math.Round(totalNetAreaSqFeet * 0.09290304, 2);
            string summary = BindingUtils.ChangeLanguage(_languageCode,
                $"Hoàn thành tính toán Ván khuôn.\n\nĐã xử lý: {succeeded} / {targetElements.Count} cấu kiện\nTổng diện tích ròng: {totalSqMeters} m²\nSố hình 3D đã tạo: {shapesCreated}\nCảnh báo / Lỗi hình học: {errorElementIds.Count}",
                $"Formwork calculation completed.\n\nProcessed: {succeeded} / {targetElements.Count} elements\nTotal Net Area: {totalSqMeters} m²\n3D Shapes Created: {shapesCreated}\nWarnings / Geometry Errors: {errorElementIds.Count}");

            System.Windows.MessageBox.Show(summary, SonnyBIMConstraint.MessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private List<Element> ResolveTargetElements()
        {
            if (!_viewModel.IsEnabledSelectedFormwork || _viewModel.IsTinhFwCauThang)
            {
                return _viewModel.SelectedElements
                    .Where(AllFormwork.IsFormworkEnabled)
                    .ToList();
            }

            BuiltInCategory[] allowed = AllFormwork.GetSelectionCategories(_viewModel.SelectedElementType);
            if (allowed.Length == 0) return [];

            string prompt = GetSelectionPrompt(_viewModel.SelectedElementType);
            var filter = new BuiltInCategorySelectionFilter(allowed);

            try
            {
                IList<Reference> refs = _uiDoc.Selection.PickObjects(ObjectType.Element, filter, prompt);
                return refs
                    .Select(r => _doc.GetElement(r.ElementId))
                    .Where(e => e != null && AllFormwork.IsFormworkEnabled(e))
                    .GroupBy(e => e.Id)
                    .Select(g => g.First())
                    .ToList();
            }
            catch (OperationCanceledException)
            {
                return [];
            }
        }

        private string GetSelectionPrompt(FormworkElementType type) =>
            type switch
            {
                FormworkElementType.Foundation => BindingUtils.ChangeLanguage(_languageCode,
                    "Chọn các Móng cần tính diện tích ván khuôn hoặc bấm ESC để thoát.",
                    "Select Structural Foundations to calculate Formwork Area or press ESC to cancel."),
                FormworkElementType.Column => BindingUtils.ChangeLanguage(_languageCode,
                    "Chọn các Cột cần tính diện tích ván khuôn hoặc bấm ESC để thoát.",
                    "Select Structural Columns to calculate Formwork Area or press ESC to cancel."),
                FormworkElementType.Beam => BindingUtils.ChangeLanguage(_languageCode,
                    "Chọn các Dầm cần tính diện tích ván khuôn hoặc bấm ESC để thoát.",
                    "Select Structural Beams to calculate Formwork Area or press ESC to cancel."),
                FormworkElementType.Floor => BindingUtils.ChangeLanguage(_languageCode,
                    "Chọn các Sàn cần tính diện tích ván khuôn hoặc bấm ESC để thoát.",
                    "Select Structural Floors to calculate Formwork Area or press ESC to cancel."),
                FormworkElementType.Wall => BindingUtils.ChangeLanguage(_languageCode,
                    "Chọn các Vách cần tính diện tích ván khuôn hoặc bấm ESC để thoát.",
                    "Select Structural Walls to calculate Formwork Area or press ESC to cancel."),
                FormworkElementType.GenericModel => BindingUtils.ChangeLanguage(_languageCode,
                    "Chọn các Generic Model cần tính diện tích ván khuôn hoặc bấm ESC để thoát.",
                    "Select Generic Models to calculate Formwork Area or press ESC to cancel."),
                FormworkElementType.Part => BindingUtils.ChangeLanguage(_languageCode,
                    "Chọn các Parts cần tính diện tích ván khuôn hoặc bấm ESC để thoát.",
                    "Select Parts to calculate Formwork Area or press ESC to cancel."),
                _ => BindingUtils.ChangeLanguage(_languageCode,
                    "Chọn các cấu kiện cần tính diện tích ván khuôn hoặc bấm ESC để thoát.",
                    "Select elements to calculate Formwork Area or press ESC to cancel.")
            };

        private void CalculateForType(
            Solid hostSolid,
            List<Element> neighbors,
            FormworkElementType type,
            Options options,
            bool isPartMode,
            ElementCalcResult result)
        {
            switch (type)
            {
                case FormworkElementType.Foundation:
                    CalculateFoundation(hostSolid, neighbors, options, isPartMode, result);
                    break;
                case FormworkElementType.Column:
                    CalculateColumn(hostSolid, neighbors, options, isPartMode, result);
                    break;
                case FormworkElementType.Beam:
                    CalculateBeamOrGeneric(hostSolid, neighbors, _viewModel.DamCongDayDam, _viewModel.DamTruDamGiaoNhau, options, isPartMode, result);
                    break;
                case FormworkElementType.GenericModel:
                    CalculateBeamOrGeneric(hostSolid, neighbors, _viewModel.CongDayGm, true, options, isPartMode, result);
                    break;
                case FormworkElementType.Floor:
                    CalculateFloor(hostSolid, neighbors, options, isPartMode, result);
                    break;
                case FormworkElementType.Wall:
                    CalculateWall(hostSolid, neighbors, options, isPartMode, result);
                    break;
                case FormworkElementType.Stair:
                    CalculateStair(hostSolid, neighbors, options, isPartMode, result);
                    break;
            }
        }

        private void CalculateFoundation(Solid hostSolid, List<Element> neighbors, Options options, bool isPartMode, ElementCalcResult result)
        {
            List<Face> verticalFaces = FormworkGeometryHelper.GetVerticalFaces(hostSolid);
            List<Face> upperInclined = _viewModel.FoundationMatNghiengPhiaTren
                ? FormworkGeometryHelper.GetUpperInclinedFaces(hostSolid)
                : [];

            var fallbackFaces = new List<Face>(verticalFaces);
            fallbackFaces.AddRange(upperInclined);

            foreach (Element neighbor in neighbors)
            {
                Solid? nSolid = FormworkGeometryHelper.GetUnifiedSolid(neighbor, options);
                if (nSolid == null) continue;

                FormworkElementType nType = ResolveNeighborType(neighbor, isPartMode);
                double area = ComputeSideContactWithFallback(hostSolid, nSolid, fallbackFaces, out bool err);
                if (err) result.HasGeometryError = true;
                AccumulateDeduction(result, nType, area);
            }

            result.SideArea = FormworkGeometryHelper.SumFaceAreas(verticalFaces);
            result.TopInclinedArea = FormworkGeometryHelper.SumFaceAreas(upperInclined);
        }

        private void CalculateColumn(Solid hostSolid, List<Element> neighbors, Options options, bool isPartMode, ElementCalcResult result)
        {
            List<Face> sideFaces = FormworkGeometryHelper.GetNonHorizontalFaces(hostSolid);
            var beams = neighbors.Where(n => ResolveNeighborType(n, isPartMode) == FormworkElementType.Beam).ToList();

            List<Element> activeNeighbors = neighbors;
            if (!_viewModel.CotTruDam)
            {
                var beamIds = new HashSet<ElementId>(beams.Select(b => b.Id));
                activeNeighbors = neighbors.Where(n => !beamIds.Contains(n.Id)).ToList();
            }
            else if (_viewModel.CotTruDamLonHonHoacBangCot && beams.Count > 0)
            {
                var wider = FormworkGeometryHelper.GetBeamsWiderOrEqualToColumn(hostSolid, beams, options);
                var allowedIds = new HashSet<ElementId>(wider.Select(b => b.Id));
                var allBeamIds = new HashSet<ElementId>(beams.Select(b => b.Id));
                activeNeighbors = neighbors.Where(n => !allBeamIds.Contains(n.Id) || allowedIds.Contains(n.Id)).ToList();
            }

            foreach (Element neighbor in activeNeighbors)
            {
                Solid? nSolid = FormworkGeometryHelper.GetUnifiedSolid(neighbor, options);
                if (nSolid == null) continue;

                FormworkElementType nType = ResolveNeighborType(neighbor, isPartMode);
                double area = ComputeSideContactWithFallback(hostSolid, nSolid, sideFaces, out bool err);
                if (err) result.HasGeometryError = true;
                AccumulateDeduction(result, nType, area);
            }

            result.SideArea = FormworkGeometryHelper.SumFaceAreas(sideFaces);
        }

        private void CalculateBeamOrGeneric(
            Solid hostSolid,
            List<Element> neighbors,
            bool includeBottom,
            bool subtractIntersectingBeams,
            Options options,
            bool isPartMode,
            ElementCalcResult result)
        {
            List<Face> sideFaces = FormworkGeometryHelper.GetNonHorizontalFaces(hostSolid);
            List<Face> bottomFaces = includeBottom
                ? FormworkGeometryHelper.GetBottomHorizontalFaces(hostSolid)
                : [];

            var (hostMin, hostMax) = FormworkGeometryHelper.GetWorldBoundingBox(hostSolid);

            List<Element> activeNeighbors = subtractIntersectingBeams
                ? neighbors
                : neighbors.Where(n => ResolveNeighborType(n, isPartMode) != FormworkElementType.Beam).ToList();

            foreach (Element neighbor in activeNeighbors)
            {
                Solid? nSolid = FormworkGeometryHelper.GetUnifiedSolid(neighbor, options);
                if (nSolid == null) continue;

                FormworkElementType nType = ResolveNeighborType(neighbor, isPartMode);
                double sideArea = ComputeSideContactWithFallback(hostSolid, nSolid, sideFaces, out bool sideErr);
                if (sideErr) result.HasGeometryError = true;
                AccumulateDeduction(result, nType, sideArea);

                if (!includeBottom) continue;

                var (nMin, nMax) = FormworkGeometryHelper.GetWorldBoundingBox(nSolid);
                double bottomContact = 0.0;
                bool bottomErr = false;

                if (nType != FormworkElementType.Floor && nMin.Z <= hostMin.Z + FormworkGeometryHelper.ElevationTolerance)
                {
                    bottomContact = FormworkGeometryHelper.ComputeIntersectionBottomArea(hostSolid, nSolid, out bottomErr);
                    if (!bottomErr && nMax.Z > hostMax.Z + FormworkGeometryHelper.ElevationTolerance)
                    {
                        double topOverlap = FormworkGeometryHelper.ComputeHostTopVsNeighborBottomArea(hostSolid, nSolid);
                        bottomContact = Math.Max(0.0, bottomContact - topOverlap);
                    }
                }
                else if (nType == FormworkElementType.Floor && nMax.Z <= hostMax.Z + FormworkGeometryHelper.ElevationTolerance)
                {
                    bottomContact = FormworkGeometryHelper.ComputeIntersectionBottomArea(hostSolid, nSolid, out bottomErr);
                }

                if (bottomErr) result.HasGeometryError = true;
                else if (bottomContact > 0) AccumulateDeduction(result, nType, bottomContact);
            }

            result.SideArea = FormworkGeometryHelper.SumFaceAreas(sideFaces);
            result.BottomArea = FormworkGeometryHelper.SumFaceAreas(bottomFaces);
        }

        private void CalculateFloor(Solid hostSolid, List<Element> neighbors, Options options, bool isPartMode, ElementCalcResult result)
        {
            var allFaces = hostSolid.GetFaces().ToList();
            if (allFaces.Count == 0) return;

            Face largest = allFaces.OrderByDescending(f => f.Area).First();
            XYZ nMax = largest.GetNormal();
            XYZ normalTop = nMax.Z >= 0 ? nMax : nMax.Negate();
            XYZ normalBottom = normalTop.Negate();

            var sideFaces = allFaces.Where(f =>
                !f.GetNormal().IsAlmostEqualTo(normalTop, FormworkGeometryHelper.NormalTolerance)
                && !f.GetNormal().IsAlmostEqualTo(normalBottom, FormworkGeometryHelper.NormalTolerance)).ToList();

            var bottomFaces = allFaces.Where(f =>
                f.GetNormal().IsAlmostEqualTo(normalBottom, FormworkGeometryHelper.NormalTolerance)).ToList();

            var (_, hostMax) = FormworkGeometryHelper.GetWorldBoundingBox(hostSolid);

            foreach (Element neighbor in neighbors)
            {
                Solid? nSolid = FormworkGeometryHelper.GetUnifiedSolid(neighbor, options);
                if (nSolid == null) continue;

                FormworkElementType nType = ResolveNeighborType(neighbor, isPartMode);
                double sideArea = ComputeSideContactWithFallback(hostSolid, nSolid, sideFaces, out bool sideErr);
                if (sideErr) result.HasGeometryError = true;
                AccumulateDeduction(result, nType, sideArea);

                if (!_viewModel.FloorTinhDay) continue;

                bool deductBottom = nType switch
                {
                    FormworkElementType.Foundation => _viewModel.FloorSubtractBottomWithFoundation,
                    FormworkElementType.Beam => _viewModel.FloorSubtractBottomWithFraming,
                    _ => _viewModel.FloorSubtractBottomWithOther
                };
                if (!deductBottom) continue;

                var (nMin, nMaxPt) = FormworkGeometryHelper.GetWorldBoundingBox(nSolid);
                if (nMin.Z + TenMillimetersInFeet >= hostMax.Z) continue;

                double bottomContact = FormworkGeometryHelper.ComputeIntersectionBottomArea(hostSolid, nSolid, out bool bottomErr);
                if (bottomErr)
                {
                    result.HasGeometryError = true;
                    continue;
                }

                if (nMaxPt.Z > hostMax.Z + FormworkGeometryHelper.ElevationTolerance)
                {
                    double topOverlap = FormworkGeometryHelper.ComputeHostTopVsNeighborBottomArea(hostSolid, nSolid);
                    bottomContact = Math.Max(0.0, bottomContact - topOverlap);
                }

                if (bottomContact > 0) AccumulateDeduction(result, nType, bottomContact);
            }

            result.SideArea = FormworkGeometryHelper.SumFaceAreas(sideFaces);
            result.BottomArea = _viewModel.FloorTinhDay ? FormworkGeometryHelper.SumFaceAreas(bottomFaces) : 0.0;
        }

        private void CalculateWall(Solid hostSolid, List<Element> neighbors, Options options, bool isPartMode, ElementCalcResult result)
        {
            var allFaces = hostSolid.GetFaces().ToList();
            List<Face> topFaces = FormworkGeometryHelper.GetTopHorizontalFaces(hostSolid);
            List<Face> bottomFaces = FormworkGeometryHelper.GetBottomHorizontalFaces(hostSolid);

            var bottomZs = bottomFaces.OfType<PlanarFace>().Select(f => f.Origin.Z).ToList();
            double? zMin = bottomZs.Count > 0 ? bottomZs.Min() : null;

            var topZs = topFaces.OfType<PlanarFace>().Select(f => f.Origin.Z).ToList();
            double? zMax = topZs.Count > 0 ? topZs.Max() : null;

            var bottomMin = zMin.HasValue
                ? bottomFaces.Where(f => f is PlanarFace pf && Math.Abs(pf.Origin.Z - zMin.Value) < FormworkGeometryHelper.ElevationTolerance).ToList()
                : [];
            var bottomMiddle = bottomFaces.Except(bottomMin).ToList();

            var topMax = zMax.HasValue
                ? topFaces.Where(f => f is PlanarFace pf && Math.Abs(pf.Origin.Z - zMax.Value) < FormworkGeometryHelper.ElevationTolerance).ToList()
                : [];
            var topMiddle = _viewModel.VachCalBottomFaceOfHoles ? topFaces.Except(topMax).ToList() : [];

            var excluded = new HashSet<Face>(bottomMin);
            foreach (Face f in topMax) excluded.Add(f);
            if (!_viewModel.VachCalBottomFaceOfHoles)
                foreach (Face f in topFaces) excluded.Add(f);

            var originFaces = allFaces.Where(f => !excluded.Contains(f)).ToList();

            List<Element> activeNeighbors = _viewModel.VachTruDauDam
                ? neighbors
                : neighbors.Where(n => ResolveNeighborType(n, isPartMode) != FormworkElementType.Beam).ToList();

            foreach (Element neighbor in activeNeighbors)
            {
                Solid? nSolid = FormworkGeometryHelper.GetUnifiedSolid(neighbor, options);
                if (nSolid == null) continue;

                FormworkElementType nType = ResolveNeighborType(neighbor, isPartMode);
                double sideArea = ComputeSideContactWithFallback(hostSolid, nSolid, originFaces, out bool sideErr);
                if (sideErr) result.HasGeometryError = true;
                AccumulateDeduction(result, nType, sideArea);

                if (bottomMiddle.Count > 0)
                {
                    double soffit = FormworkGeometryHelper.ComputePlanarFaceFallbackIntersectionArea(bottomMiddle, nSolid, out bool err);
                    if (err) result.HasGeometryError = true;
                    AccumulateDeduction(result, nType, soffit);
                }

                if (topMiddle.Count > 0)
                {
                    double sill = FormworkGeometryHelper.ComputePlanarFaceFallbackIntersectionArea(topMiddle, nSolid, out bool err);
                    if (err) result.HasGeometryError = true;
                    AccumulateDeduction(result, nType, sill);
                }
            }

            result.SideArea = FormworkGeometryHelper.SumFaceAreas(originFaces);
        }

        private void CalculateStair(Solid hostSolid, List<Element> neighbors, Options options, bool isPartMode, ElementCalcResult result)
        {
            var allFaces = hostSolid.GetFaces().ToList();
            List<Face> verticalFaces = FormworkGeometryHelper.GetVerticalFaces(hostSolid);
            List<Face> upperInclined = _viewModel.StairMatNghiengBanThangPhiaTren
                ? FormworkGeometryHelper.GetUpperInclinedFaces(hostSolid)
                : [];
            var bottomFaces = allFaces.Where(f => f.GetNormal().Z < -0.01).ToList();

            var (_, stairMax) = FormworkGeometryHelper.GetWorldBoundingBox(hostSolid);

            foreach (Element neighbor in neighbors)
            {
                Solid? nSolid = FormworkGeometryHelper.GetUnifiedSolid(neighbor, options);
                if (nSolid == null) continue;

                FormworkElementType nType = ResolveNeighborType(neighbor, isPartMode);
                double sideArea = ComputeSideContactWithFallback(hostSolid, nSolid, verticalFaces, out bool sideErr);
                if (sideErr) result.HasGeometryError = true;
                AccumulateDeduction(result, nType, sideArea);

                bool deductBottom = nType == FormworkElementType.Beam
                    ? _viewModel.StairSubtractBottomWithFraming
                    : _viewModel.StairSubtractBottomWithOther;
                if (!deductBottom) continue;

                var (_, nMax) = FormworkGeometryHelper.GetWorldBoundingBox(nSolid);
                if (nMax.Z >= stairMax.Z) continue;

                double bottomContact = FormworkGeometryHelper.ComputeIntersectionBottomArea(hostSolid, nSolid, out bool bottomErr);
                if (bottomErr) result.HasGeometryError = true;
                else if (bottomContact > 0) AccumulateDeduction(result, nType, bottomContact);
            }

            result.SideArea = FormworkGeometryHelper.SumFaceAreas(verticalFaces);
            result.BottomArea = FormworkGeometryHelper.SumFaceAreas(bottomFaces);
            result.TopInclinedArea = FormworkGeometryHelper.SumFaceAreas(upperInclined);
        }

        private static double ComputeSideContactWithFallback(Solid hostSolid, Solid neighborSolid, List<Face> fallbackFaces, out bool hadError)
        {
            double area = FormworkGeometryHelper.ComputeIntersectionSidesArea(hostSolid, neighborSolid, out bool unionFailed);
            if (!unionFailed)
            {
                hadError = false;
                return area;
            }

            return FormworkGeometryHelper.ComputePlanarFaceFallbackIntersectionArea(fallbackFaces, neighborSolid, out hadError);
        }

        private static FormworkElementType ResolveNeighborType(Element neighbor, bool isPartMode)
        {
            if (isPartMode && AllFormwork.IsCategory(neighbor, BuiltInCategory.OST_Parts))
                return AllFormwork.ResolvePartType(neighbor);

            return AllFormwork.ResolveElementType(neighbor) ?? FormworkElementType.GenericModel;
        }

        private static void AccumulateDeduction(ElementCalcResult result, FormworkElementType neighborType, double area)
        {
            if (area <= 0) return;
            switch (neighborType)
            {
                case FormworkElementType.Foundation: result.SubFoundation += area; break;
                case FormworkElementType.Beam: result.SubBeam += area; break;
                case FormworkElementType.Column: result.SubColumn += area; break;
                case FormworkElementType.Wall: result.SubWall += area; break;
                case FormworkElementType.Floor: result.SubFloor += area; break;
                default: result.SubGeneric += area; break;
            }
        }

        private static void WriteParameters(Element el, ElementCalcResult r)
        {
            SetDouble(el, FormworkSharedParameters.FW_Parameter, r.NetArea);

            if (r.IsPartElement)
            {
                SetDouble(el, FormworkSharedParameters.FW_Part_Total_Parameter, r.TotalOrigin);
                SetDouble(el, FormworkSharedParameters.FW_Part_Bottom_Parameter, r.BottomArea);
                SetDeductions(el, r,
                    FormworkSharedParameters.FW_Part_SubFoun_Parameter,
                    FormworkSharedParameters.FW_Part_SubBeam_Parameter,
                    FormworkSharedParameters.FW_Part_SubCol_Parameter,
                    FormworkSharedParameters.FW_Part_SubWall_Parameter,
                    FormworkSharedParameters.FW_Part_SubFloor_Parameter,
                    FormworkSharedParameters.FW_Part_SubGeneric_Parameter);
                return;
            }

            switch (r.ResolvedType)
            {
                case FormworkElementType.Foundation:
                    SetDouble(el, FormworkSharedParameters.FW_Foun_Sides_Parameter, r.SideArea);
                    SetDouble(el, FormworkSharedParameters.FW_Foun_Top_Parameter, r.TopInclinedArea);
                    SetDeductions(el, r,
                        FormworkSharedParameters.FW_Foun_SubFoun_Parameter,
                        FormworkSharedParameters.FW_Foun_SubBeam_Parameter,
                        FormworkSharedParameters.FW_Foun_SubCol_Parameter,
                        FormworkSharedParameters.FW_Foun_SubWall_Parameter,
                        FormworkSharedParameters.FW_Foun_SubFloor_Parameter,
                        FormworkSharedParameters.FW_Foun_SubGeneric_Parameter);
                    break;

                case FormworkElementType.Column:
                    SetDouble(el, FormworkSharedParameters.FW_Col_Total_Parameter, r.SideArea);
                    SetDeductions(el, r,
                        FormworkSharedParameters.FW_Col_SubFoun_Parameter,
                        FormworkSharedParameters.FW_Col_SubBeam_Parameter,
                        FormworkSharedParameters.FW_Col_SubCol_Parameter,
                        FormworkSharedParameters.FW_Col_SubWall_Parameter,
                        FormworkSharedParameters.FW_Col_SubFloor_Parameter,
                        FormworkSharedParameters.FW_Col_SubGeneric_Parameter);
                    break;

                case FormworkElementType.Beam:
                    SetDouble(el, FormworkSharedParameters.FW_Beam_Total_Parameter, r.TotalOrigin);
                    SetDouble(el, FormworkSharedParameters.FW_Beam_Bottom_Parameter, r.BottomArea);
                    SetDeductions(el, r,
                        FormworkSharedParameters.FW_Beam_SubFoun_Parameter,
                        FormworkSharedParameters.FW_Beam_SubBeam_Parameter,
                        FormworkSharedParameters.FW_Beam_SubCol_Parameter,
                        FormworkSharedParameters.FW_Beam_SubWall_Parameter,
                        FormworkSharedParameters.FW_Beam_SubFloor_Parameter,
                        FormworkSharedParameters.FW_Beam_SubGeneric_Parameter);
                    break;

                case FormworkElementType.Floor:
                case FormworkElementType.Stair:
                    SetDouble(el, FormworkSharedParameters.FW_Floor_Day_Parameter, r.BottomArea);
                    SetDouble(el, FormworkSharedParameters.FW_Floor_Sides_Parameter, r.SideArea);
                    SetDouble(el, FormworkSharedParameters.FW_Floor_Top_Parameter, r.TopInclinedArea);
                    SetDeductions(el, r,
                        FormworkSharedParameters.FW_Floor_SubFoun_Parameter,
                        FormworkSharedParameters.FW_Floor_SubBeam_Parameter,
                        FormworkSharedParameters.FW_Floor_SubCol_Parameter,
                        FormworkSharedParameters.FW_Floor_SubWall_Parameter,
                        FormworkSharedParameters.FW_Floor_SubFloor_Parameter,
                        FormworkSharedParameters.FW_Floor_SubGeneric_Parameter);
                    break;

                case FormworkElementType.Wall:
                    SetDouble(el, FormworkSharedParameters.FW_Wall_Total_Parameter, r.TotalOrigin);
                    SetDeductions(el, r,
                        FormworkSharedParameters.FW_Wall_SubFoun_Parameter,
                        FormworkSharedParameters.FW_Wall_SubBeam_Parameter,
                        FormworkSharedParameters.FW_Wall_SubCol_Parameter,
                        FormworkSharedParameters.FW_Wall_SubWall_Parameter,
                        FormworkSharedParameters.FW_Wall_SubFloor_Parameter,
                        FormworkSharedParameters.FW_Wall_SubGeneric_Parameter);
                    break;

                case FormworkElementType.GenericModel:
                    SetDouble(el, FormworkSharedParameters.FW_GM_Total_Parameter, r.TotalOrigin);
                    SetDouble(el, FormworkSharedParameters.FW_GM_Bottom_Parameter, r.BottomArea);
                    SetDeductions(el, r,
                        FormworkSharedParameters.FW_GM_SubFoun_Parameter,
                        FormworkSharedParameters.FW_GM_SubBeam_Parameter,
                        FormworkSharedParameters.FW_GM_SubCol_Parameter,
                        FormworkSharedParameters.FW_GM_SubWall_Parameter,
                        FormworkSharedParameters.FW_GM_SubFloor_Parameter,
                        FormworkSharedParameters.FW_GM_SubGeneric_Parameter);
                    break;
            }
        }

        private static void SetDeductions(Element el, ElementCalcResult r,
            string subFoun, string subBeam, string subCol, string subWall, string subFloor, string subGeneric)
        {
            SetDouble(el, subFoun, r.SubFoundation);
            SetDouble(el, subBeam, r.SubBeam);
            SetDouble(el, subCol, r.SubColumn);
            SetDouble(el, subWall, r.SubWall);
            SetDouble(el, subFloor, r.SubFloor);
            SetDouble(el, subGeneric, r.SubGeneric);
        }

        private static void SetDouble(Element el, string name, double value)
        {
            Parameter? p = el.LookupParameter(name);
            if (p is { IsReadOnly: false }) p.Set(value);
        }

        private sealed class BuiltInCategorySelectionFilter(BuiltInCategory[] allowed) : ISelectionFilter
        {
            private readonly HashSet<BuiltInCategory> _allowed = [.. allowed];

            public bool AllowElement(Element elem)
            {
                BuiltInCategory? bic = AllFormwork.GetBuiltInCategory(elem);
                return bic.HasValue && _allowed.Contains(bic.Value);
            }

            public bool AllowReference(Reference reference, XYZ position) => false;
        }
    }
}
