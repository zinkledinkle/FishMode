using Daybreak.Hooks.V1;
using MonoMod.Cil;
using System.Collections.Generic;
using System.Reflection;
using Terraria;
using Terraria.Enums;
using Terraria.ObjectData;

namespace FishMode.Common.VanillaChanges;

public static class UnderwaterPlacementAndPlants
{
    [OnLoad] 
    private static void Load()
    {
        On_TileObjectData.addTile += static (orig, type) =>
        {
            TileObjectData.newTile.WaterDeath = false;
            TileObjectData.newTile.WaterPlacement = LiquidPlacement.Allowed;
            orig(type);
        };
        On_TileObjectData.addBaseTile += static (orig, out type) =>
        {
            TileObjectData.newTile.WaterDeath = false;
            TileObjectData.newTile.WaterPlacement = LiquidPlacement.Allowed;
            orig(out type);
        };
        On_TileObjectData.addSubTile_int += static (orig, type) =>
        {
            TileObjectData.newSubTile.WaterDeath = false;
            TileObjectData.newSubTile.WaterPlacement = LiquidPlacement.Allowed;
            orig(type);
        };
        static void RemoveWaterDeathAssignment(ILContext il)
        {
            var c = new ILCursor(il);
            while (c.TryGotoNext(i => i.MatchLdsfld(typeof(Main).GetField(nameof(Main.tileWaterDeath)))))
            {
                if (!c.TryGotoNext(i => i.MatchStelemI1())) continue;
                c.EmitPop();
                c.EmitLdcI4(0); //replace with false
                c.Index++;
            }
        };
        IL_Main.Initialize_TileAndNPCData2 += RemoveWaterDeathAssignment;
        IL_Main.Initialize_TileAndNPCData1_Part2 += RemoveWaterDeathAssignment;

        static void PretendLiquidsDontExist(ILContext il)
        {
            var c = new ILCursor(il);
            while (c.TryGotoNext(MoveType.After, i => i.MatchCall(typeof(Tile).GetMethod("get_liquid", BindingFlags.Public | BindingFlags.Instance))))
            {
                c.EmitPop();
                c.EmitLdcI4(0); //no 
            }
        }

        IL_WorldGen.GrowAlch += PretendLiquidsDontExist;
        IL_WorldGen.GrowTree += PretendLiquidsDontExist;
        IL_WorldGen.GrowEpicTree += PretendLiquidsDontExist;
        IL_WorldGen.GrowPalmTree += PretendLiquidsDontExist;
        IL_WorldGen.GrowTreeWithSettings += PretendLiquidsDontExist;
        IL_WorldGen.GrowSpike += PretendLiquidsDontExist;
        IL_WorldGen.UpdateWorld_GrassGrowth += PretendLiquidsDontExist;
    }
}