using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class HydrosonicBoom : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(-40, -440);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(ALittleShellpHere), typeof(Archerfish), typeof(ArrowWhisperer)];
    public override void Apply(Player player) { }
}
