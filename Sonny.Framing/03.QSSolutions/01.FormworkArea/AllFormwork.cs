// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

namespace SonnyBIM
{
    public enum FormworkElementType
    {
        Foundation,
        Column,
        Beam,
        Floor,
        Wall,
        GenericModel,
        Part,
        Stair
    }

    internal class AllFormwork
    {
        public string SlabFoundation { get; set; }
        public string StructuralColumn { get; set; }
        public string StructuralFraming { get; set; }
        public string Floor { get; set; }
        public string Wall { get; set; }
        public string GenericModel { get; set; }
        public string Part { get; set; }
        internal List<string> AllFormworks { get; set; }

        public AllFormwork(string languageCode)
        {
            SlabFoundation = BindingUtils.ChangeLanguage(languageCode,
                "Móng",
                "Structural Foundation");

            StructuralColumn = BindingUtils.ChangeLanguage(languageCode,
                "Cột kết cấu",
                "Structural Column");

            StructuralFraming = BindingUtils.ChangeLanguage(languageCode,
                "Dầm",
                "Structural Framing");

            Floor = BindingUtils.ChangeLanguage(languageCode,
                "Sàn kết cấu",
                "Structural Floor");

            Wall = BindingUtils.ChangeLanguage(languageCode,
                "Vách kết cấu",
                "Structural Wall");

            GenericModel = BindingUtils.ChangeLanguage(languageCode,
                "Generic Model",
                "Generic Model");

            Part = BindingUtils.ChangeLanguage(languageCode,
                "Part",
                "Part");

            AllFormworks = new List<string>
            {
                SlabFoundation,
                StructuralColumn,
                StructuralFraming,
                Floor,
                Wall,
                GenericModel,
                Part
            };
        }

        public FormworkElementType ToElementType(string? displayName)
        {
            if (string.IsNullOrEmpty(displayName)) return FormworkElementType.Beam;
            if (displayName == SlabFoundation) return FormworkElementType.Foundation;
            if (displayName == StructuralColumn) return FormworkElementType.Column;
            if (displayName == StructuralFraming) return FormworkElementType.Beam;
            if (displayName == Floor) return FormworkElementType.Floor;
            if (displayName == Wall) return FormworkElementType.Wall;
            if (displayName == GenericModel) return FormworkElementType.GenericModel;
            if (displayName == Part) return FormworkElementType.Part;
            return FormworkElementType.Beam;
        }

        public string FromElementType(FormworkElementType type) =>
            type switch
            {
                FormworkElementType.Foundation => SlabFoundation,
                FormworkElementType.Column => StructuralColumn,
                FormworkElementType.Beam => StructuralFraming,
                FormworkElementType.Floor => Floor,
                FormworkElementType.Wall => Wall,
                FormworkElementType.GenericModel => GenericModel,
                FormworkElementType.Part => Part,
                _ => StructuralFraming
            };

        public static BuiltInCategory? GetBuiltInCategory(Element? element)
        {
            if (element?.Category == null) return null;

#if REVIT2023_OR_GREATER
            BuiltInCategory bic = element.Category.BuiltInCategory;
            return bic == BuiltInCategory.INVALID ? null : bic;
#else
            int id = element.Category.Id.IntegerValue;
            return Enum.IsDefined(typeof(BuiltInCategory), id) ? (BuiltInCategory)id : null;
#endif
        }

        public static bool IsCategory(Element? element, BuiltInCategory target) =>
            GetBuiltInCategory(element) == target;

        public static bool IsSupportedFormworkElement(Element? element)
        {
            BuiltInCategory? bic = GetBuiltInCategory(element);
            return bic is BuiltInCategory.OST_StructuralFoundation
                or BuiltInCategory.OST_StructuralColumns
                or BuiltInCategory.OST_Columns
                or BuiltInCategory.OST_StructuralFraming
                or BuiltInCategory.OST_Floors
                or BuiltInCategory.OST_Walls
                or BuiltInCategory.OST_GenericModel
                or BuiltInCategory.OST_Parts
                or BuiltInCategory.OST_Stairs;
        }

        public static FormworkElementType? ResolveElementType(Element? element, bool forceStair = false)
        {
            if (element == null) return null;
            if (forceStair) return FormworkElementType.Stair;

            BuiltInCategory? bic = GetBuiltInCategory(element);
            return bic switch
            {
                BuiltInCategory.OST_StructuralFoundation => FormworkElementType.Foundation,
                BuiltInCategory.OST_StructuralColumns or BuiltInCategory.OST_Columns => FormworkElementType.Column,
                BuiltInCategory.OST_StructuralFraming => FormworkElementType.Beam,
                BuiltInCategory.OST_Floors => FormworkElementType.Floor,
                BuiltInCategory.OST_Walls => FormworkElementType.Wall,
                BuiltInCategory.OST_GenericModel => FormworkElementType.GenericModel,
                BuiltInCategory.OST_Stairs => FormworkElementType.Stair,
                BuiltInCategory.OST_Parts => ResolvePartType(element),
                _ => null
            };
        }

        public static FormworkElementType ResolvePartType(Element partElement)
        {
            Parameter? param = partElement.LookupParameter(FormworkSharedParameters.FW_Part_Type_Parameter);
            string? val = param?.AsString();

            if (string.IsNullOrWhiteSpace(val)) return FormworkElementType.GenericModel;
            if (val.Equals(FormworkSharedParameters.FW_Part_Type_Value_Foundation, StringComparison.OrdinalIgnoreCase))
                return FormworkElementType.Foundation;
            if (val.Equals(FormworkSharedParameters.FW_Part_Type_Value_Column, StringComparison.OrdinalIgnoreCase))
                return FormworkElementType.Column;
            if (val.Equals(FormworkSharedParameters.FW_Part_Type_Value_Beam, StringComparison.OrdinalIgnoreCase))
                return FormworkElementType.Beam;
            if (val.Equals(FormworkSharedParameters.FW_Part_Type_Value_Floor, StringComparison.OrdinalIgnoreCase))
                return FormworkElementType.Floor;
            if (val.Equals(FormworkSharedParameters.FW_Part_Type_Value_Wall, StringComparison.OrdinalIgnoreCase))
                return FormworkElementType.Wall;

            return FormworkElementType.GenericModel;
        }

        public static bool IsFormworkEnabled(Element element)
        {
            Parameter? p = element.LookupParameter(FormworkSharedParameters.FW_Enable);
            return p == null || !p.HasValue || p.AsInteger() == 1;
        }

        public static bool IsFormworkEnabledSelf(Element element)
        {
            Parameter? p = element.LookupParameter(FormworkSharedParameters.FW_EnableSelf);
            return p == null || !p.HasValue || p.AsInteger() == 1;
        }

        public static BuiltInCategory[] GetSelectionCategories(FormworkElementType type) =>
            type switch
            {
                FormworkElementType.Foundation => [BuiltInCategory.OST_StructuralFoundation],
                FormworkElementType.Column => [BuiltInCategory.OST_StructuralColumns, BuiltInCategory.OST_Columns],
                FormworkElementType.Beam => [BuiltInCategory.OST_StructuralFraming],
                FormworkElementType.Floor => [BuiltInCategory.OST_Floors],
                FormworkElementType.Wall => [BuiltInCategory.OST_Walls],
                FormworkElementType.GenericModel => [BuiltInCategory.OST_GenericModel],
                FormworkElementType.Part => [BuiltInCategory.OST_Parts],
                FormworkElementType.Stair => [BuiltInCategory.OST_Stairs],
                _ => []
            };
    }
}
