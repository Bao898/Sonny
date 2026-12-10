// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

namespace SonnyBIM
{
    public class DocumentUtils
    {
        public static List<ElementFilter> GetAllElementCategoryFilter()
        {
            ElementCategoryFilter rebar =
                new ElementCategoryFilter(BuiltInCategory.OST_Rebar);
            ElementCategoryFilter areaReinf =
                new ElementCategoryFilter(BuiltInCategory.OST_AreaRein);
            ElementCategoryFilter fabricAreas =
                new ElementCategoryFilter(BuiltInCategory.OST_FabricAreas);
            ElementCategoryFilter fabricReinforcement =
                new ElementCategoryFilter(BuiltInCategory.OST_FabricReinforcement);
            ElementCategoryFilter pathRein =
                new ElementCategoryFilter(BuiltInCategory.OST_PathRein);

            ElementCategoryFilter foundation =
                new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation);
            ElementCategoryFilter floors =
                new ElementCategoryFilter(BuiltInCategory.OST_Floors);
            ElementCategoryFilter framing =
                new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming);
            ElementCategoryFilter structuralColumns =
                new ElementCategoryFilter(BuiltInCategory.OST_StructuralColumns);
            ElementCategoryFilter columns =
                new ElementCategoryFilter(BuiltInCategory.OST_Columns);
            ElementCategoryFilter walls =
                new ElementCategoryFilter(BuiltInCategory.OST_Walls);
            ElementCategoryFilter roofs =
                new ElementCategoryFilter(BuiltInCategory.OST_Roofs);
            ElementCategoryFilter ceilings =
                new ElementCategoryFilter(BuiltInCategory.OST_Ceilings);
            ElementCategoryFilter detailComponents =
                new ElementCategoryFilter(BuiltInCategory.OST_DetailComponents);
            ElementCategoryFilter doors =
                new ElementCategoryFilter(BuiltInCategory.OST_Doors);
            ElementCategoryFilter genericModel =
                new ElementCategoryFilter(BuiltInCategory.OST_GenericModel);
            ElementCategoryFilter windows =
                new ElementCategoryFilter(BuiltInCategory.OST_Windows);
            ElementCategoryFilter parts =
                new ElementCategoryFilter(BuiltInCategory.OST_Parts);
            ElementCategoryFilter stairsRailing =
                new ElementCategoryFilter(BuiltInCategory.OST_StairsRailing);
            ElementCategoryFilter stairs =
                new ElementCategoryFilter(BuiltInCategory.OST_Stairs);
            ElementCategoryFilter stairsLandings =
                new ElementCategoryFilter(BuiltInCategory.OST_StairsLandings);
            ElementCategoryFilter stairsRuns =
                new ElementCategoryFilter(BuiltInCategory.OST_StairsRuns);
            ElementCategoryFilter railingTopRail =
                new ElementCategoryFilter(BuiltInCategory.OST_RailingTopRail);
            ElementCategoryFilter roomsTopRail =
                new ElementCategoryFilter(BuiltInCategory.OST_Rooms);

            ElementCategoryFilter pipeCurves =
                new ElementCategoryFilter(BuiltInCategory.OST_PipeCurves);
            ElementCategoryFilter pipeFitting =
                new ElementCategoryFilter(BuiltInCategory.OST_PipeFitting);
            ElementCategoryFilter pipingSystem =
                new ElementCategoryFilter(BuiltInCategory.OST_PipingSystem);
            ElementCategoryFilter pipeAccessory =
                new ElementCategoryFilter(BuiltInCategory.OST_PipeAccessory);

            ElementCategoryFilter ductCurves =
                new ElementCategoryFilter(BuiltInCategory.OST_DuctCurves);
            ElementCategoryFilter ductFitting =
                new ElementCategoryFilter(BuiltInCategory.OST_DuctFitting);
            ElementCategoryFilter ductTerminal =
                new ElementCategoryFilter(BuiltInCategory.OST_DuctTerminal);
            ElementCategoryFilter ductAccessory =
                new ElementCategoryFilter(BuiltInCategory.OST_DuctAccessory);
            ElementCategoryFilter flexDuctCurves =
                new ElementCategoryFilter(BuiltInCategory.OST_FlexDuctCurves);
            ElementCategoryFilter mechanicalEquipment =
                new ElementCategoryFilter(BuiltInCategory.OST_MechanicalEquipment);

            ElementCategoryFilter electricalCircuit =
                new ElementCategoryFilter(BuiltInCategory.OST_ElectricalCircuit);
            ElementCategoryFilter sprinklers =
                new ElementCategoryFilter(BuiltInCategory.OST_Sprinklers);
            ElementCategoryFilter electricalEquipment =
                new ElementCategoryFilter(BuiltInCategory.OST_ElectricalEquipment);
            ElementCategoryFilter electricalFixtures =
                new ElementCategoryFilter(BuiltInCategory.OST_ElectricalFixtures);
            ElementCategoryFilter lightingFixtures =
                new ElementCategoryFilter(BuiltInCategory.OST_LightingFixtures);
            ElementCategoryFilter lightingDevices =
                new ElementCategoryFilter(BuiltInCategory.OST_LightingDevices);
            ElementCategoryFilter cableTrayFitting =
                new ElementCategoryFilter(BuiltInCategory.OST_CableTrayFitting);
            ElementCategoryFilter cableTray =
                new ElementCategoryFilter(BuiltInCategory.OST_CableTray);
            ElementCategoryFilter dataDevices =
                new ElementCategoryFilter(BuiltInCategory.OST_DataDevices);
            ElementCategoryFilter securityDevices =
                new ElementCategoryFilter(BuiltInCategory.OST_SecurityDevices);

            ElementCategoryFilter topography =
                new ElementCategoryFilter(BuiltInCategory.OST_Topography);
            ElementCategoryFilter topographySurface =
                new ElementCategoryFilter(BuiltInCategory.OST_TopographySurface);
            ElementCategoryFilter grid =
                new ElementCategoryFilter(BuiltInCategory.OST_Grids);
            ElementCategoryFilter level =
                new ElementCategoryFilter(BuiltInCategory.OST_Levels);
            ElementCategoryFilter referencePlane =
                new ElementCategoryFilter(BuiltInCategory.OST_CLines);
            ElementCategoryFilter rasterImages =
                new ElementCategoryFilter(BuiltInCategory.OST_RasterImages);
            ElementCategoryFilter textNotes =
                new ElementCategoryFilter(BuiltInCategory.OST_TextNotes);
            ElementCategoryFilter viewports =
                new ElementCategoryFilter(BuiltInCategory.OST_Viewports);
            ElementCategoryFilter titleBlocks =
                new ElementCategoryFilter(BuiltInCategory.OST_TitleBlocks);
            ElementCategoryFilter scheduleGraphics =
                new ElementCategoryFilter(BuiltInCategory.OST_ScheduleGraphics);
            ElementCategoryFilter furniture =
                new ElementCategoryFilter(BuiltInCategory.OST_Furniture);
            ElementCategoryFilter planting =
                new ElementCategoryFilter(BuiltInCategory.OST_Planting);
            ElementCategoryFilter mass =
                new ElementCategoryFilter(BuiltInCategory.OST_Mass);
            ElementCategoryFilter entourage =
                new ElementCategoryFilter(BuiltInCategory.OST_Entourage);
            ElementCategoryFilter site =
                new ElementCategoryFilter(BuiltInCategory.OST_Site);
            ElementCategoryFilter plumbingFixtures =
                new ElementCategoryFilter(BuiltInCategory.OST_PlumbingFixtures);
            ElementCategoryFilter specialityEquipment =
                new ElementCategoryFilter(BuiltInCategory.OST_SpecialityEquipment);
            ElementCategoryFilter casework =
                new ElementCategoryFilter(BuiltInCategory.OST_Casework);
            ElementCategoryFilter furnitureSystems =
                new ElementCategoryFilter(BuiltInCategory.OST_FurnitureSystems);

            ElementCategoryFilter views =
                new ElementCategoryFilter(BuiltInCategory.OST_Views);
            ElementCategoryFilter sheets =
                new ElementCategoryFilter(BuiltInCategory.OST_Sheets);
            ElementCategoryFilter lines =
                new ElementCategoryFilter(BuiltInCategory.OST_Lines);


            return new List<ElementFilter>()
            {
                views,sheets,lines,
                rebar,areaReinf,fabricAreas,fabricReinforcement,pathRein,
                foundation,floors,framing,structuralColumns,columns,
                walls,roofs,ceilings,doors,detailComponents,
                genericModel,windows,parts/*,divisions*/,stairsRailing,stairs,stairsLandings,
                stairsRuns,railingTopRail,roomsTopRail,
                pipeCurves,pipeFitting,pipingSystem,pipeAccessory,ductCurves,
                ductFitting,ductTerminal,ductAccessory,flexDuctCurves,mechanicalEquipment,electricalCircuit,
                sprinklers,electricalEquipment,electricalFixtures,lightingFixtures,lightingDevices,
                cableTrayFitting,cableTray,dataDevices,securityDevices,topography,topographySurface,
                grid,level,referencePlane,rasterImages,textNotes,viewports,titleBlocks,scheduleGraphics,
                furniture,planting,mass,entourage,site,plumbingFixtures,specialityEquipment,casework,
                furnitureSystems
            };
        }
    }
}


