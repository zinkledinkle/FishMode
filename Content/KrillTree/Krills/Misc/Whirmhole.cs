using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class Whirmhole : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(420, 500);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Frogfish), typeof(PortaPool), typeof(Zebrafish)];
    public override void Apply(Player player) { }
}
