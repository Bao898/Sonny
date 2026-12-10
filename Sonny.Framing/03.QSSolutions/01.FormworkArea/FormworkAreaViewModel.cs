// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

using System.IO;
using System.Reflection;
using System.Windows.Input;
using Autodesk.Revit.UI;
using CommunityToolkit.Mvvm.Input;

namespace SonnyBIM
{
    public class FormworkAreaViewModel : ViewModelBaseNew
    {
        #region Private Fields

        private string _languageCode = LanguageData.GetLanguageSetting();
        private LanguageData _selectedLanguage = null!;
        private string _selectedFormwork = string.Empty;
        private bool _isTinhFwCauThang;
        private bool _cotTruDam;
        private bool _cotTruDamLonHonCot;
        private bool _floorTinhDay;
        private bool _hasPreSelection;

        internal AllFormwork AllFormworkHelper = null!;
        internal bool IsCalculateForPart;
        internal FormworkElementType SelectedElementType = FormworkElementType.Beam;

        #endregion

        public FormworkAreaViewModel(UIDocument uidoc)
        {
            Doc = uidoc.Document;
            UiDoc = uidoc;
            Initialize();
        }

        #region Language & Captions

        [Obfuscation]
        public LanguageData SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                _selectedLanguage = value ?? AllLanguage[0];
                _languageCode = _selectedLanguage.Code;

                RefreshFormworkListForLanguage();
                ChangeLanguage();
                SonnySetting.SaveSonnySetting(_languageCode);
                OnPropertyChanged();
            }
        }

        [Obfuscation] public string HeaderCalculateCap { get; set; } = string.Empty;
        [Obfuscation] public string ElementCategoryCap { get; set; } = string.Empty;
        [Obfuscation] public string ScopeElementsCap { get; set; } = string.Empty;
        [Obfuscation] public string ScopeElementsTooltipCap { get; set; } = string.Empty;
        [Obfuscation] public string CurrentViewCap { get; set; } = string.Empty;
        [Obfuscation] public string CurrentSelectionCap { get; set; } = string.Empty;
        [Obfuscation] public string SettingCap { get; set; } = string.Empty;
        [Obfuscation] public string CalculateCap { get; set; } = string.Empty;

        [Obfuscation] public string TenCalculate { get; set; } = string.Empty;
        [Obfuscation] public string ToolTipCalculate { get; set; } = string.Empty;
        [Obfuscation] public string TenTinhFWCauThang { get; set; } = string.Empty;
        [Obfuscation] public string TenCreateFWShape { get; set; } = string.Empty;
        [Obfuscation] public string ToolTipCreateDirecShape { get; set; } = string.Empty;

        [Obfuscation] public string FormworkFoundationCap { get; set; } = string.Empty;
        [Obfuscation] public string FoundationMatNghiengPhiaTrenCap { get; set; } = string.Empty;

        [Obfuscation] public string FormworkColumnCap { get; set; } = string.Empty;
        [Obfuscation] public string SubtractBeamCap { get; set; } = string.Empty;
        [Obfuscation] public string SubtractBeamWiderColumnCap { get; set; } = string.Empty;

        [Obfuscation] public string FormworkWallCap { get; set; } = string.Empty;
        [Obfuscation] public string CalculateBottomCap { get; set; } = string.Empty;
        [Obfuscation] public string CalculateTooltipBottomCap { get; set; } = string.Empty;
        [Obfuscation] public string SubtractEndBeamCap { get; set; } = string.Empty;

        [Obfuscation] public string FormworkBeamCap { get; set; } = string.Empty;
        [Obfuscation] public string CalculateAreaBottomBeamCap { get; set; } = string.Empty;
        [Obfuscation] public string CalculateAreaBottomBeamToolTipCap { get; set; } = string.Empty;
        [Obfuscation] public string SubtractBeamIntersectCap { get; set; } = string.Empty;

        [Obfuscation] public string FormworkFloorCap { get; set; } = string.Empty;
        [Obfuscation] public string CalculateAreaBottomFloorCap { get; set; } = string.Empty;
        [Obfuscation] public string CalculateAreaBottomFloorToolTipCap { get; set; } = string.Empty;
        [Obfuscation] public string FloorSubtractBottomWithFramingCap { get; set; } = string.Empty;
        [Obfuscation] public string FloorSubtractBottomWithFramingToolTipCap { get; set; } = string.Empty;
        [Obfuscation] public string FloorSubtractBottomWithFoundationCap { get; set; } = string.Empty;
        [Obfuscation] public string FloorSubtractBottomWithFoundationToolTipCap { get; set; } = string.Empty;
        [Obfuscation] public string FloorSubtractBottomWithFloorCap { get; set; } = string.Empty;
        [Obfuscation] public string FloorSubtractBottomWithFloorToolTipCap { get; set; } = string.Empty;

        [Obfuscation] public string FormworkStairCap { get; set; } = string.Empty;
        [Obfuscation] public string StairMatNghiengBanThangPhiaTrenCap { get; set; } = string.Empty;
        [Obfuscation] public string StairSubtractBottomWithFramingCap { get; set; } = string.Empty;
        [Obfuscation] public string StairSubtractBottomWithOtherCap { get; set; } = string.Empty;

        [Obfuscation] public string FormworkGMCap { get; set; } = string.Empty;
        [Obfuscation] public string CalculateAreaBottomGMCap { get; set; } = string.Empty;

        [Obfuscation] public string TenShowAndHide { get; set; } = string.Empty;
        [Obfuscation] public string TenSelectFormworkShape { get; set; } = string.Empty;

        #endregion

        #region Data & Rule Properties

        [Obfuscation] public List<string> AllFormworks { get; set; } = [];
        [Obfuscation] public List<Element> SelectedElements { get; set; } = [];
        [Obfuscation] public List<ElementId> CurrentSelectionIds { get; set; } = [];

        [Obfuscation]
        public string SelectedFormwork
        {
            get => _selectedFormwork;
            set
            {
                _selectedFormwork = value ?? string.Empty;
                if (AllFormworkHelper != null)
                {
                    SelectedElementType = AllFormworkHelper.ToElementType(_selectedFormwork);
                    IsCalculateForPart = SelectedElementType == FormworkElementType.Part;
                }
                OnPropertyChanged();
            }
        }

        [Obfuscation] public bool IsEnabledSelectedFormwork { get; set; } = true;
        [Obfuscation] public bool IsCurrentViewScope { get; set; } = true;
        [Obfuscation] public bool IsCurrentSelectionScope { get; set; }

        [Obfuscation] public bool IsCalculate { get; set; } = true;
        [Obfuscation] public bool IsCreateDirecShape { get; set; }

        [Obfuscation]
        public bool IsTinhFwCauThang
        {
            get => _isTinhFwCauThang;
            set
            {
                _isTinhFwCauThang = value;
                IsEnabledSelectedFormwork = !value && !_hasPreSelection;
                if (value) IsCalculate = true;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEnabledSelectedFormwork));
                OnPropertyChanged(nameof(IsCalculate));
            }
        }

        // Foundation
        [Obfuscation] public bool FoundationMatNghiengPhiaTren { get; set; }

        // Column
        [Obfuscation]
        public bool CotTruDam
        {
            get => _cotTruDam;
            set
            {
                _cotTruDam = value;
                CotTruDamLonHonCotEnable = value;
                if (!value) CotTruDamLonHonHoacBangCot = false;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CotTruDamLonHonCotEnable));
            }
        }

        [Obfuscation]
        public bool CotTruDamLonHonHoacBangCot
        {
            get => _cotTruDamLonHonCot;
            set
            {
                _cotTruDamLonHonCot = value;
                OnPropertyChanged();
            }
        }

        [Obfuscation] public bool CotTruDamLonHonCotEnable { get; set; } = true;

        // Wall
        [Obfuscation] public bool VachCalBottomFaceOfHoles { get; set; }
        [Obfuscation] public bool VachTruDauDam { get; set; } = true;

        // Beam
        [Obfuscation] public bool DamCongDayDam { get; set; }
        [Obfuscation] public bool DamTruDamGiaoNhau { get; set; } = true;

        // Floor
        [Obfuscation]
        public bool FloorTinhDay
        {
            get => _floorTinhDay;
            set
            {
                _floorTinhDay = value;
                if (!value)
                {
                    FloorSubtractBottomWithFraming = false;
                    FloorSubtractBottomWithFoundation = false;
                    FloorSubtractBottomWithOther = false;
                }
                FloorSubtractBottomEnable = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FloorSubtractBottomWithFraming));
                OnPropertyChanged(nameof(FloorSubtractBottomWithFoundation));
                OnPropertyChanged(nameof(FloorSubtractBottomWithOther));
                OnPropertyChanged(nameof(FloorSubtractBottomEnable));
            }
        }

        [Obfuscation] public bool FloorSubtractBottomWithFraming { get; set; }
        [Obfuscation] public bool FloorSubtractBottomWithFoundation { get; set; }
        [Obfuscation] public bool FloorSubtractBottomWithOther { get; set; }
        [Obfuscation] public bool FloorSubtractBottomEnable { get; set; } = true;

        // Stair
        [Obfuscation] public bool StairMatNghiengBanThangPhiaTren { get; set; }
        [Obfuscation] public bool StairSubtractBottomWithFraming { get; set; }
        [Obfuscation] public bool StairSubtractBottomWithOther { get; set; }

        // Generic Model
        [Obfuscation] public bool CongDayGm { get; set; } = true;

        // Commands
        [Obfuscation] public ICommand CommandShowAndHide { get; set; } = null!;
        [Obfuscation] public ICommand CommandSelectFormworkShape { get; set; } = null!;

        #endregion

        #region Initialization

        private void Initialize()
        {
            AllLanguage = LanguageData.AllLanguage;
            AllFormworkHelper = new AllFormwork(_languageCode);
            AllFormworks = AllFormworkHelper.AllFormworks;

            // Defaults
            IsCurrentViewScope = true;
            IsCurrentSelectionScope = false;
            IsCalculate = true;
            CotTruDam = true;
            VachTruDauDam = true;
            DamTruDamGiaoNhau = true;
            FloorTinhDay = true;
            CongDayGm = true;
            SelectedFormwork = AllFormworkHelper.StructuralFraming;

            LoadLatestSetting();
            SetupCommands();

            // Set SelectedLanguage last so UI captions refresh cleanly
            _selectedLanguage = AllLanguage.FirstOrDefault(item => item.Code.Equals(_languageCode)) ?? AllLanguage[0];
            ChangeLanguage();

            // Detect pre-selected elements (version-safe BuiltInCategory, fixing AlphaBIM long vs int bug)
            CurrentSelectionIds = UiDoc.Selection.GetElementIds().ToList();
            if (CurrentSelectionIds.Count > 0)
            {
                SelectedElements = CurrentSelectionIds
                    .Select(Doc.GetElement)
                    .Where(AllFormwork.IsSupportedFormworkElement)
                    .Cast<Element>()
                    .ToList();

                if (SelectedElements.Count > 0)
                {
                    _hasPreSelection = true;
                    Element first = SelectedElements[0];
                    FormworkElementType? inferred = AllFormwork.IsCategory(first, BuiltInCategory.OST_Parts)
                        ? FormworkElementType.Part
                        : AllFormwork.ResolveElementType(first);

                    if (inferred.HasValue)
                    {
                        SelectedElementType = inferred.Value;
                        SelectedFormwork = AllFormworkHelper.FromElementType(inferred.Value);
                    }

                    IsEnabledSelectedFormwork = false;
                }
            }

            // Ensure all shared parameters exist in the active Revit document
            FormworkSharedParameters.EnsureAllParameters(Doc);
        }

        private void RefreshFormworkListForLanguage()
        {
            FormworkElementType currentType = SelectedElementType;
            AllFormworkHelper = new AllFormwork(_languageCode);
            AllFormworks = AllFormworkHelper.AllFormworks;
            _selectedFormwork = AllFormworkHelper.FromElementType(currentType);
            OnPropertyChanged(nameof(AllFormworks));
            OnPropertyChanged(nameof(SelectedFormwork));
        }

        private void SetupCommands()
        {
            CommandShowAndHide = new RelayCommand(() =>
            {
                try
                {
                    using (Transaction tran = new Transaction(Doc, "Show/Hide Formwork Shape"))
                    {
                        tran.Start();
                        FormworkShapeHelper.ToggleShowHideShapes(Doc);
                        tran.Commit();
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.Message, SonnyBIMConstraint.MessageBoxCaption);
                }
            });

            CommandSelectFormworkShape = new RelayCommand(() =>
            {
                try
                {
                    int count = FormworkShapeHelper.SelectAllShapesInActiveView(UiDoc);
                    if (count == 0)
                    {
                        string msg = BindingUtils.ChangeLanguage(_languageCode,
                            "Không tìm thấy diễn họa ván khuôn 3D nào trong view hiện tại.",
                            "No formwork 3D shapes found in the active view.");
                        System.Windows.MessageBox.Show(msg, SonnyBIMConstraint.MessageBoxCaption);
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.Message, SonnyBIMConstraint.MessageBoxCaption);
                }
            });
        }

        #endregion

        #region Localization

        private void ChangeLanguage()
        {
            ChangeLanguageViewModelBaseNew(_languageCode);

            TitleCaption = BindingUtils.ChangeLanguage(_languageCode,
                "TÍNH TOÁN DIỆN TÍCH VÁN KHUÔN",
                "CALCULATE THE FORMWORK AREA");

            HeaderCalculateCap = BindingUtils.ChangeLanguage(_languageCode,
                "PHẠM VI TÍNH TOÁN",
                "CALCULATE SCOPE");

            ElementCategoryCap = BindingUtils.ChangeLanguage(_languageCode,
                "Chọn loại cấu kiện",
                "Choose Element Category");

            ScopeElementsCap = BindingUtils.ChangeLanguage(_languageCode,
                "Phạm vi các đối tượng lấy để trừ diện tích tiếp xúc",
                "Scope elements used to calculate intersect area");

            ScopeElementsTooltipCap = BindingUtils.ChangeLanguage(_languageCode,
                "Phạm vi đối tượng dùng để tính toán diện tích tiếp xúc với mỗi đối tượng cần tính ván khuôn.",
                "The scope of elements used to calculate intersection area with each element.");

            CurrentViewCap = BindingUtils.ChangeLanguage(_languageCode,
                "View Hiện Tại",
                "Current View");

            CurrentSelectionCap = BindingUtils.ChangeLanguage(_languageCode,
                "Các Đối Tượng Được Chọn",
                "Current Selection");

            SettingCap = BindingUtils.ChangeLanguage(_languageCode,
                "THIẾT LẬP QUY TẮC TÍNH",
                "SETTING RULES");

            TenCalculate = BindingUtils.ChangeLanguage(_languageCode,
                "Tính toán diện tích Ván khuôn",
                "Calculate Formwork Area");

            ToolTipCalculate = BindingUtils.ChangeLanguage(_languageCode,
                "Kích chọn để tính toán diện tích Ván khuôn và ghi vào Shared Parameters.",
                "Check to calculate Formwork Area and write to Shared Parameters.");

            TenTinhFWCauThang = BindingUtils.ChangeLanguage(_languageCode,
                "Tính Ván khuôn cho Cầu thang",
                "Calculate for Stair");

            TenCreateFWShape = BindingUtils.ChangeLanguage(_languageCode,
                "Diễn họa Ván khuôn 3D",
                "Create Formwork Shape");

            ToolTipCreateDirecShape = BindingUtils.ChangeLanguage(_languageCode,
                "Kích chọn để tạo diễn họa ván khuôn 3D (DirectShape).",
                "Check to create 3D DirectShape formwork visualization.");

            FormworkFoundationCap = BindingUtils.ChangeLanguage(_languageCode,
                "Móng",
                "Structural Foundation");

            FoundationMatNghiengPhiaTrenCap = BindingUtils.ChangeLanguage(_languageCode,
                "Tính toán mặt nghiêng phía trên của Móng",
                "Include upper inclined faces of Foundation");

            FormworkColumnCap = BindingUtils.ChangeLanguage(_languageCode,
                "Cột Kết cấu",
                "Structural Column");

            SubtractBeamCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích tiếp xúc với Dầm",
                "Subtract area intersecting with Beams");

            SubtractBeamWiderColumnCap = BindingUtils.ChangeLanguage(_languageCode,
                "Chỉ trừ những Dầm có bề rộng lớn hơn hoặc bằng Cột",
                "Only subtract Beams wider than or equal to Column");

            FormworkWallCap = BindingUtils.ChangeLanguage(_languageCode,
                "Vách Kết cấu",
                "Structural Wall");

            CalculateBottomCap = BindingUtils.ChangeLanguage(_languageCode,
                "Tính toán mặt đáy của lỗ mở",
                "Include bottom surface of openings");

            CalculateTooltipBottomCap = BindingUtils.ChangeLanguage(_languageCode,
                "Kích chọn để tính diện tích mặt đáy (cạnh dưới) của các lỗ mở trong Vách.",
                "Check to include bottom surface area of openings in Wall.");

            SubtractEndBeamCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích tiếp xúc với đầu Dầm",
                "Subtract area intersecting with Beam ends");

            FormworkBeamCap = BindingUtils.ChangeLanguage(_languageCode,
                "Dầm Kết cấu",
                "Structural Framing");

            CalculateAreaBottomBeamCap = BindingUtils.ChangeLanguage(_languageCode,
                "Tính toán mặt đáy của Dầm",
                "Include bottom surface of Beam");

            CalculateAreaBottomBeamToolTipCap = BindingUtils.ChangeLanguage(_languageCode,
                "Kích chọn để tính diện tích mặt đáy của Dầm.",
                "Check to calculate bottom surface area of Beam.");

            SubtractBeamIntersectCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích Dầm giao nhau",
                "Subtract area of intersecting Beams");

            FormworkFloorCap = BindingUtils.ChangeLanguage(_languageCode,
                "Sàn Kết cấu",
                "Structural Floor");

            CalculateAreaBottomFloorCap = BindingUtils.ChangeLanguage(_languageCode,
                "Tính toán mặt đáy của Sàn",
                "Include bottom surface of Floor");

            CalculateAreaBottomFloorToolTipCap = BindingUtils.ChangeLanguage(_languageCode,
                "Kích chọn để tính diện tích mặt đáy của Sàn.",
                "Check to calculate bottom surface area of Floor.");

            FloorSubtractBottomWithFramingCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích mặt đáy tiếp xúc với Dầm",
                "Subtract bottom surface intersecting Beams");

            FloorSubtractBottomWithFramingToolTipCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích đáy Sàn tiếp xúc với Dầm.",
                "Subtract Floor bottom area intersecting with Beams.");

            FloorSubtractBottomWithFoundationCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích mặt đáy tiếp xúc với Móng",
                "Subtract bottom surface intersecting Foundations");

            FloorSubtractBottomWithFoundationToolTipCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích đáy Sàn tiếp xúc với Móng.",
                "Subtract Floor bottom area intersecting with Foundations.");

            FloorSubtractBottomWithFloorCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích mặt đáy tiếp xúc với Sàn/Vách/Cột/Generic Model",
                "Subtract bottom surface intersecting Floor/Wall/Column/Generic Model");

            FloorSubtractBottomWithFloorToolTipCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích đáy Sàn tiếp xúc với Sàn, Vách, Cột và Generic Model.",
                "Subtract Floor bottom area intersecting with Floor/Wall/Column/Generic Model.");

            FormworkStairCap = BindingUtils.ChangeLanguage(_languageCode,
                "Cầu thang Kết cấu",
                "Structural Stair");

            StairMatNghiengBanThangPhiaTrenCap = BindingUtils.ChangeLanguage(_languageCode,
                "Tính toán mặt nghiêng phía trên của bản thang",
                "Include upper inclined faces of Stair slab");

            StairSubtractBottomWithFramingCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích mặt đáy tiếp xúc với Dầm",
                "Subtract bottom surface intersecting Beams");

            StairSubtractBottomWithOtherCap = BindingUtils.ChangeLanguage(_languageCode,
                "Trừ diện tích mặt đáy tiếp xúc với Móng/Sàn/Vách/Cột/Generic Model",
                "Subtract bottom surface intersecting Foundation/Floor/Wall/Column/Generic Model");

            FormworkGMCap = BindingUtils.ChangeLanguage(_languageCode,
                "Generic Model",
                "Generic Model");

            CalculateAreaBottomGMCap = BindingUtils.ChangeLanguage(_languageCode,
                "Tính toán mặt đáy của Generic Model",
                "Include bottom surface of Generic Model");

            TenShowAndHide = BindingUtils.ChangeLanguage(_languageCode,
                "HIỆN / ẨN",
                "SHOW / HIDE");

            TenSelectFormworkShape = BindingUtils.ChangeLanguage(_languageCode,
                "CHỌN SHAPE",
                "SELECT SHAPE");

            CalculateCap = BindingUtils.ChangeLanguage(_languageCode,
                "TÍNH TOÁN",
                "CALCULATE");

            OnPropertyChangedAll(this);
        }

        #endregion

        #region Settings Persistence

        private void LoadLatestSetting()
        {
            if (!File.Exists(PathSetting.FormworkAreaSetting)) return;

            try
            {
                var repo = new SettingRepository<FormworkAreaSetting>();
                FormworkAreaSetting? s = repo.GetSetting(PathSetting.FormworkAreaSetting);
                if (s == null) return;

                SelectedElementType = s.SelectedElementType;
                SelectedFormwork = AllFormworkHelper.FromElementType(s.SelectedElementType);

                IsCurrentViewScope = s.IsCurrentViewScope || !s.IsCurrentSelectionScope;
                IsCurrentSelectionScope = s.IsCurrentSelectionScope;

                IsCalculate = s.IsCalculate;
                IsTinhFwCauThang = s.IsTinhFwCauThang;
                IsCreateDirecShape = s.IsCreateDirecShape;

                FoundationMatNghiengPhiaTren = s.FoundationMatNghiengPhiaTren;

                CotTruDam = s.CotTruDam;
                CotTruDamLonHonHoacBangCot = s.CotTruDam && s.CotTruDamLonHonHoacBangCot;

                VachCalBottomFaceOfHoles = s.VachCalBottomFaceOfHoles;
                VachTruDauDam = s.VachTruDauDam;

                DamCongDayDam = s.DamCongDayDam;
                DamTruDamGiaoNhau = s.DamTruDamGiaoNhau;

                FloorTinhDay = s.FloorTinhDay;
                FloorSubtractBottomWithFraming = s.FloorTinhDay && s.FloorSubtractBottomWithFraming;
                FloorSubtractBottomWithFoundation = s.FloorTinhDay && s.FloorSubtractBottomWithFoundation;
                FloorSubtractBottomWithOther = s.FloorTinhDay && s.FloorSubtractBottomWithOther;

                StairMatNghiengBanThangPhiaTren = s.StairMatNghiengBanThangPhiaTren;
                StairSubtractBottomWithFraming = s.StairSubtractBottomWithFraming;
                StairSubtractBottomWithOther = s.StairSubtractBottomWithOther;

                CongDayGm = s.GmCongDayGm;
            }
            catch
            {
                // Ignore corrupted settings file and keep defaults
            }
        }

        internal void SaveSetting()
        {
            try
            {
                if (!Directory.Exists(SonnyBIMConstraint.SettingFolder))
                    Directory.CreateDirectory(SonnyBIMConstraint.SettingFolder);

                var repo = new SettingRepository<FormworkAreaSetting>();
                var s = new FormworkAreaSetting
                {
                    SelectedElementType = SelectedElementType,
                    SelectedFormwork = SelectedFormwork,
                    IsCurrentViewScope = IsCurrentViewScope,
                    IsCurrentSelectionScope = IsCurrentSelectionScope,
                    IsCalculate = IsCalculate,
                    IsTinhFwCauThang = IsTinhFwCauThang,
                    IsCreateDirecShape = IsCreateDirecShape,
                    FoundationMatNghiengPhiaTren = FoundationMatNghiengPhiaTren,
                    CotTruDam = CotTruDam,
                    CotTruDamLonHonHoacBangCot = CotTruDamLonHonHoacBangCot,
                    VachCalBottomFaceOfHoles = VachCalBottomFaceOfHoles,
                    VachTruDauDam = VachTruDauDam,
                    DamCongDayDam = DamCongDayDam,
                    DamTruDamGiaoNhau = DamTruDamGiaoNhau,
                    FloorTinhDay = FloorTinhDay,
                    FloorSubtractBottomWithFraming = FloorSubtractBottomWithFraming,
                    FloorSubtractBottomWithFoundation = FloorSubtractBottomWithFoundation,
                    FloorSubtractBottomWithOther = FloorSubtractBottomWithOther,
                    StairMatNghiengBanThangPhiaTren = StairMatNghiengBanThangPhiaTren,
                    StairSubtractBottomWithFraming = StairSubtractBottomWithFraming,
                    StairSubtractBottomWithOther = StairSubtractBottomWithOther,
                    GmCongDayGm = CongDayGm
                };

                repo.SaveSetting(s, PathSetting.FormworkAreaSetting);
            }
            catch
            {
                // Non-fatal
            }
        }

        #endregion
    }
}
