using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class ImmuneFishtem : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(260, 280);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(ScaleMail), typeof(Sailfish)];
    public override void Apply(Player player) { }
}
