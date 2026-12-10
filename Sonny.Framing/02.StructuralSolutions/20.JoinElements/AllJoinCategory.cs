// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

namespace SonnyBIM
{
    internal static class AllJoinCategory
    {
        #region All Category will choice to Auto Join

        /// <summary>
        /// Tên xuất hiện ở Data grid
        /// </summary>
        internal const string Beam = "Structural Framing";

        /// <summary>
        /// Tên xuất hiện ở Data grid
        /// </summary>
        internal const string StructuralColumn = "Structural Column";

        /// <summary>
        /// Tên xuất hiện ở Data grid
        /// </summary>
        internal const string StructuralWall = "Structural Wall";

        /// <summary>
        /// Tên xuất hiện ở Data grid
        /// </summary>
        internal const string StructuralFloor = "Structural Floor";

        /// <summary>
        /// Tên xuất hiện ở Data grid
        /// </summary>
        internal const string StructuralFoundation = "Structural Foundation";

        /// <summary>
        /// Tên xuất hiện ở Data grid
        /// </summary>
        internal const string ArchitecturalFloor = "Architectural Floor";

        /// <summary>
        /// Tên xuất hiện ở Data grid
        /// </summary>
        internal const string AllCategory = "All";

        #endregion All Category will choice to Auto Join


        #region Category Id

        /// <summary>
        /// (int)BuiltInCategory.OST_StructuralFraming
        /// </summary>
        internal static int BeamCategoryId { get; set; } = (int)BuiltInCategory.OST_StructuralFraming;

        /// <summary>
        /// (int)BuiltInCategory.OST_StructuralColumns
        /// </summary>
        internal static int StructuralColumnCategoryId { get; set; } = (int)BuiltInCategory.OST_StructuralColumns;

        /// <summary>
        /// (int)BuiltInCategory.OST_StructuralColumns
        /// </summary>
        internal static int StructuralFoundationCategoryId { get; set; } = (int)BuiltInCategory.OST_StructuralFoundation;

        /// <summary>
        /// 0
        /// </summary>
        internal static int ArchitecturalFloorCategoryId { get; set; } = 0;

        /// <summary>
        /// 1
        /// </summary>
        internal static int StructuralFloorCategoryId { get; set; } = 1;

        /// <summary>
        /// 2
        /// </summary>
        internal static int ArchitecturalWallCategoryId { get; set; } = 2;

        /// <summary>
        /// 3
        /// </summary>
        internal static int StructuralWallCategoryId { get; set; } = 3;

        /// <summary>
        /// 4
        /// </summary>
        internal static int AllCategoryId { get; set; } = 4;

        #endregion Category Id


        public static List<string> AllCategoryPriority = new List<string>() { Beam, StructuralColumn, StructuralFloor, StructuralFoundation, StructuralWall };

        public static List<string> AllCutCategory = new List<string>() { Beam, StructuralColumn, StructuralFloor, StructuralFoundation, StructuralWall, AllCategory };
    }
}
