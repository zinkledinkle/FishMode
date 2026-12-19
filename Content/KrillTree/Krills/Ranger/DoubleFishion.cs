using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class DoubleFishion : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(-140, -260);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(ArrowWhisperer)];
    public override void Apply(Player player) { }
}
