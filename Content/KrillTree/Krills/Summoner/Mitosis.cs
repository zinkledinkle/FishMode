using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class Mitosis : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(-360, 380);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(OneKrillionMinions), typeof(SuperMichael)];
    public override void Apply(Player player) { }
}
