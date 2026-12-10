// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

using System.Reflection;

namespace SonnyBIM
{
    [Obfuscation]
    public class FormworkAreaSetting
    {
        public FormworkElementType SelectedElementType { get; set; } = FormworkElementType.Beam;
        public string? SelectedFormwork { get; set; }

        public bool IsCurrentViewScope { get; set; } = true;
        public bool IsCurrentSelectionScope { get; set; }

        public bool IsCalculate { get; set; } = true;
        public bool IsTinhFwCauThang { get; set; }
        public bool IsCreateDirecShape { get; set; }

        // Foundation
        public bool FoundationMatNghiengPhiaTren { get; set; }

        // Column
        public bool CotTruDam { get; set; } = true;
        public bool CotTruDamLonHonHoacBangCot { get; set; }

        // Wall
        public bool VachCalBottomFaceOfHoles { get; set; }
        public bool VachTruDauDam { get; set; } = true;

        // Beam
        public bool DamCongDayDam { get; set; }
        public bool DamTruDamGiaoNhau { get; set; } = true;

        // Floor
        public bool FloorTinhDay { get; set; } = true;
        public bool FloorSubtractBottomWithFraming { get; set; }
        public bool FloorSubtractBottomWithFoundation { get; set; }
        public bool FloorSubtractBottomWithOther { get; set; }

        // Stair
        public bool StairMatNghiengBanThangPhiaTren { get; set; }
        public bool StairSubtractBottomWithFraming { get; set; }
        public bool StairSubtractBottomWithOther { get; set; }

        // Generic Model
        public bool GmCongDayGm { get; set; } = true;
    }
}
