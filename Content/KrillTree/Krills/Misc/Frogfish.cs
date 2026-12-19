using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class Frogfish : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(500, 440);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(PortaPool), typeof(SlipperyScales), typeof(Whirmhole)];
    public override void Apply(Player player) { }
}
