using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class ScaleMail : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(360, 260);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Electrogenesis)];
    public override void Apply(Player player) { }
}
