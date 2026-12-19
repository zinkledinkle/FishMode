using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class VampireSquid : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(480, -40);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Polterguppy), typeof(SharkMagic)];
    public override void Apply(Player player) { }
}
