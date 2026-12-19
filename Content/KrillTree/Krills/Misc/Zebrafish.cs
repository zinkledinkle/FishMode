using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class Zebrafish : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(320, 500);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Fortifish), typeof(Whirmhole)];
    public override void Apply(Player player) { }
}
