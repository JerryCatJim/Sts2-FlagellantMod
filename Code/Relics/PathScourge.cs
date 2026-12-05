using BaseLib.Utils;
using DD2ModConfig.Code.Abstract;
using DD2ModConfig.Code.Core;
using Flagellant.Code.Character;
using Flagellant.Code.Helper;
using Flagellant.Code.ResoluteOrMeltdown;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Flagellant.Code.Relics;

[Pool(typeof(FlagellantRelicPool))]
public class PathScourge : PathWanderer, IModifyHpPercentEnterToxicAdditional
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override VariantType PathType => VariantType.Scourge;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        RMHoverTipFactory.FromResoluteOrMeltdown<ToxicMeltdown>()
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("AdditionalHpPercent", 15)
    ];

    public bool TryModifyHpPercentEnterToxicAdditional(Creature creature, decimal amount, out decimal modifiedAmount, bool silent)
    {
        if (amount <= 0m || Owner.Creature.CombatState == null || CombatManager.Instance.IsOverOrEnding || creature == null || creature != Owner.Creature)
        {
            modifiedAmount = amount;
            return false;
        }
        modifiedAmount = amount + DynamicVars["AdditionalHpPercent"].BaseValue;
        return false;
    }
}