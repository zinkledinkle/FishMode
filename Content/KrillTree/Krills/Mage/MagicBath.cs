using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class MagicBath : Krill
{
    public override int Level => 1;
    public override Vector2 Position => new(200, -20);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(ManaDischarge)];
    public override void Apply(Player player) { }
}
