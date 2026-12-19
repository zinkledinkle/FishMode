using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class Fortifish : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(220, 480);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Sailfish), typeof(Zebrafish)];
    public override void Apply(Player player) { }
}
