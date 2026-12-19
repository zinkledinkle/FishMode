using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class Bioluminescence : Krill
{
    public override int Level => 1;
    public override Vector2 Position => new(60, 80);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Gillpower), typeof(Pufferfish)];
    public override void Apply(Player player) { }
}
