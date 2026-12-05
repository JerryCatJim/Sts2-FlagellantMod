using BaseLib.Utils;
using DD2ModConfig.Code.Powers;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class AcidRain_Exanimate : AcidRain_Wanderer
{
    protected override bool ShouldGlowGoldInternal => IsLowHealth();
    public AcidRain_Exanimate() : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
        WithCalculatedDamage(4, ((CardModel card, Creature? c) =>
        {
            if (card is AcidRain_Exanimate myCard && myCard.IsLowHealth())
            {
                return myCard.DynamicVars["LowHealthUpgraded"].BaseValue;
            }
            return 0;
        }
        ), ValueProp.Move, 1);
        WithPoison(4, 1);
        WithAnimName("AcidRain");
        WithVar("LowHealthUpgraded", 3, 1);
        WithPower<ComboPower>(1);  //要注册过这个类型的值 才能在Formatter中正确解析{ComboPower:{comboIcons()}}等类似的格式
        WithKeyword(FlagellantKeywords.Path);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.CombatState == null) return;

        await CardAttackWithCustomAnim(this, cardPlay).Execute(choiceContext);
        foreach (Creature hittableEnemy in base.CombatState.HittableEnemies)
        {
            await CommonActions.Apply<PoisonPower>(choiceContext, hittableEnemy, this);
        }
    }
    public override decimal ModifyPowerAmountGivenAdditive(PowerModel power, Creature giver, decimal amount, Creature? target, CardModel? cardSource)
    {
        if (power != null && power is PoisonPower && amount > 0m && giver == Owner.Creature && target != Owner.Creature
            && IsLowHealth() && cardSource == this)
        {
            return DynamicVars["LowHealthUpgraded"].BaseValue;
        }
        return 0m;
    }
}