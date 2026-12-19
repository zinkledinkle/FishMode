using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class Ghostfish : Krill
{
    public override int Level => 1;
    public override Vector2 Position => new(100, -40);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(MagicBath), typeof(Mananibble)];
    public override void Apply(Player player) { }
}
