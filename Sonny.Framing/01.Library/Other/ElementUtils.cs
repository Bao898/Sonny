// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

using System.Windows.Forms.Design;

namespace SonnyBIM
{
    public static class ElementUtils
    {

        public static Solid GetSolidMax(this Element element)
        {
            Options options = new Options();
            options.DetailLevel = ViewDetailLevel.Fine;
            GeometryElement geometry = element.get_Geometry(options);

            if (!geometry.IsGeometryElement()) {
                return null;
            }

            List<Solid> solids = element.GetSolids();
            if (solids.Count == 0) {
                return null;
            }

            double maxVolumn = solids.Max(solid => solid.Volume);

            return solids.FirstOrDefault(solid => Math.Abs(solid.Volume - maxVolumn) < 0.001);
        }

        /// <summary>
        /// Cắt element biCat bởi element uuTien hoặc Unjoin 2 element khi isJoin = false
        /// </summary>
        /// <param name="uuTien">Element ưu tiên</param>
        /// <param name="biCat">Element bị cắt</param>
        /// <param name="isJoin">Join 2 element lại</param>
        /// <param name="isReverse"> Đảo ngược thứ tự ưu tiên</param>
        public static void AutoJoin(this Element uuTien, Element biCat,
                        bool isJoin = true, bool isReverse = false)
        {
            try {
                Document doc = uuTien.Document;
                if (isJoin) {
                    if (!JoinGeometryUtils.AreElementsJoined(doc, uuTien, biCat)) {
                        JoinGeometryUtils.JoinGeometry(doc, uuTien, biCat);
                    }
                    if (!JoinGeometryUtils.IsCuttingElementInJoin(doc, uuTien, biCat)) {
                        JoinGeometryUtils.SwitchJoinOrder(doc, biCat, uuTien);
                    }

                    if (isReverse) {
                        JoinGeometryUtils.SwitchJoinOrder(doc, biCat, uuTien);
                    }
                }
                else { // Unjoin 2 element
                    if (JoinGeometryUtils.AreElementsJoined(doc, uuTien, biCat)) {
                        JoinGeometryUtils.UnjoinGeometry(doc, uuTien, biCat);
                    }
                }
            }
            catch (Exception )
            {
            }
        }
    }

}

