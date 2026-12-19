using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class Shellekenesis : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(780, -100);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Krakatation)];
    public override void Apply(Player player) { }
}
