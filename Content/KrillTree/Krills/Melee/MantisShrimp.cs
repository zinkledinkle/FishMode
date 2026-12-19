using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class MantisShrimp : Krill
{
    public override int Level => 1;
    public override Vector2 Position => new(-160, -120);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(BobbitWorm), typeof(Swordfish)];
    public override void Apply(Player player) { }
}
