using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class ALittleShellpHere : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(0, -560);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(MegaDoubleBubbleTrouble)];
    public override void Apply(Player player) { }
}
