// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

namespace SonnyBIM
{
    public static class GeometryUtils
    {
        /// <summary>
        ///     Get Direction of Location currve of Wall/Beam
        ///     Trả về null khi dầm được dựng bằng model in place
        /// </summary>
        /// <param name="element"></param>
        public static XYZ GetDirection(this Element element)
        {
            LocationCurve locationCurve
                = element.Location as LocationCurve;

            if (locationCurve == null) return null;
            return locationCurve.Curve.Direction()?.Normalize();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="geomElem">geomElem</param>
        /// <returns></returns>
        public static bool IsGeometryElement(this GeometryElement geomElem)
        {
            foreach (GeometryObject geomObj in geomElem)
                if (geomObj is Solid)
                {
                    var solid = (Solid)geomObj;
                    if (solid.Volume > Convert.ToDouble("0")) return true;
                }
                else if (geomObj is GeometryInstance)
                {
                    // geomInstance
                    GeometryInstance geomInstance = (GeometryInstance)geomObj;
                    GeometryElement geoElem = geomInstance.GetInstanceGeometry();

                    // lặp lại
                    foreach (GeometryObject geomObj2 in geoElem)
                        if (geomObj2 is Solid)
                        {
                            var solid = (Solid)geomObj2;
                            if (solid.Volume > Convert.ToDouble("0"))
                                return true;
                        }
                }

            return false;
        }
    }
}


