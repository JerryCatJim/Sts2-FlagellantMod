using BaseLib.Utils;
using DD2ModConfig.Code.Powers;
using Flagellant.Code.Abstract;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flagellant.Code.Cards.Common;

[Pool(typeof(FlagellantCardPool))]
public class SufferAlone : FlagellantCardModel
{
    protected override bool ShouldGlowGoldInternal => HasAnyComboMarkedEnemy;
    public SufferAlone() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(13,4);
        WithLossPercent(13);
        WithHealingPercent(13);
        WithAnimName("Punish");
        WithPower<ComboPower>(1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardAttackWithCustomAnim(this, cardPlay).Execute(choiceContext);

        bool shouldHeal = false;
        if (cardPlay.Target != null && cardPlay.Target.GetPower<ComboPower>() is ComboPower comboP)
        {
            shouldHeal = true;
            //DO NOT use Decrement or Remove, Need receive the applier to trigger ComboPower amount decreased Event by "AfterComboChanged"(IAfterComboChanged Interface).
            await PowerCmd.ModifyAmount(choiceContext, comboP, -1, Owner.Creature, this);
        }
        await CreatureCmd.Damage(choiceContext, Owner.Creature, GetLossPercentHp(), ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        if (shouldHeal) 
        {
            await CreatureCmd.Heal(Owner.Creature, GetHealingPercentHp());
        }
    }
}
