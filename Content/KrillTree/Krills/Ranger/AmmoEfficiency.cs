using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class AmmoEfficiency : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(120, -300);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(BubbleBlaster), typeof(BubbleBlower)];
    public override void Apply(Player player) { }
}
