using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class Archerfish : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(80, -460);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(ALittleShellpHere), typeof(BubbleBlaster), typeof(BubbleBombardier), typeof(HydrosonicBoom)];
    public override void Apply(Player player) { }
}
