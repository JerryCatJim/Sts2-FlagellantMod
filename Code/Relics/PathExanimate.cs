using BaseLib.Utils;
using Flagellant.Code.Character;
using Flagellant.Code.Helper;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;

namespace Flagellant.Code.Relics;

[Pool(typeof(FlagellantRelicPool))]
public class PathExanimate : PathWanderer
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    public override VariantType PathType => VariantType.Exanimate;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<PoisonPower>()
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("LowHealthPercent", 30m),
        new DynamicVar("IncreasePoisonAmount", 2m)
    ];

    public override decimal ModifyPowerAmountGivenAdditive(PowerModel power, Creature giver, decimal amount, Creature? target, CardModel? cardSource)
    {
        if (power != null && power is PoisonPower && amount > 0m && giver == Owner.Creature && target != Owner.Creature
            && IsLowHealth())
        {
            return DynamicVars["IncreasePoisonAmount"].BaseValue;
        }
        return 0m;
    }
    public override Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (creature == base.Owner.Creature)
        {
            base.Status = IsLowHealth() ? RelicStatus.Active : RelicStatus.Normal;
        }
        return base.AfterCurrentHpChanged(creature, delta);
    }

    public override Task AfterObtained()
    {
        base.Status = IsLowHealth() ? RelicStatus.Active : RelicStatus.Normal;
        return base.AfterObtained();
    }

    public override Task BeforeCombatStart()
    {
        base.Status = IsLowHealth() ? RelicStatus.Active : RelicStatus.Normal;
        return base.BeforeCombatStart();
    }

    public override Task AfterCombatVictory(CombatRoom room)
    {
        base.Status = RelicStatus.Normal;
        return base.AfterCombatVictory(room);
    }

    private bool IsLowHealth()
    {
        if (base.Owner.Creature == null) return false;

        decimal Percent = DynamicVars.ContainsKey("LowHealthPercent") ? DynamicVars["LowHealthPercent"].BaseValue : 0m;
        return (decimal)base.Owner.Creature.CurrentHp / (decimal)base.Owner.Creature.MaxHp * 100m <= Percent;
    }
}