// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

using System.Reflection;

namespace SonnyBIM
{
    public static class SolidUtils
    {

        /// <summary>
        /// Trả về true khi 2 Solid giao nhau
        /// </summary>
        /// <param name="solid1"></param>
        /// <param name="solid2"></param>
        /// <returns></returns>
        public static bool CheckSolidIntersectSolid(this Solid solid1, Solid solid2)
        {
            if (solid1 == null || solid2 == null) {
                MethodBase.GetCurrentMethod().InforMethodException();
                return false;
            }

            Solid unionSolid = BooleanOperationsUtils.ExecuteBooleanOperation(solid1, solid2, BooleanOperationsType.Union);
            double area = solid1.SurfaceArea + solid2.SurfaceArea - unionSolid.SurfaceArea;
            if (Math.Abs(area) > 1e-9) {
                return true;
            }
            return false;
        }
    }
}


