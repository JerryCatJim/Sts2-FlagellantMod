using BaseLib.Utils;
using DD2ModConfig.Code.Powers;
using Flagellant.Code.Abstract;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Flagellant.Code.Cards.Rare;

[Pool(typeof(FlagellantCardPool))]
public class BeingTowardsDeath : FlagellantCardModel
{
    protected override bool ShouldGlowGoldInternal => HasAnyComboMarkedEnemy;

    private int _timesPlayedThisCombat;
    private int TimesPlayedThisCombat
    {
        get
        {
            return _timesPlayedThisCombat;
        }
        set
        {
            AssertMutable();
            _timesPlayedThisCombat = value;
        }
    }

    public BeingTowardsDeath() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithAnimName("Punish");
        WithKeyword(CardKeyword.Retain, UpgradeType.Add);
        WithCalculatedDamage(0, (CardModel card, Creature? creature) =>
        {
            var entry = CombatManager.Instance.History.Entries
            .OfType<DamageReceivedEntry>()
            .Where(e => e.Dealer == card.Owner.Creature
            && e.Receiver == card.Owner.Creature
            && e.Result.UnblockedDamage > 0);
            return entry?.Sum(e => e.Result.UnblockedDamage) ?? 0m;
        }
        );
        WithPower<ComboPower>(1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target != null && cardPlay.Target.GetPower<ComboPower>() is ComboPower comboP)
        {
            TimesPlayedThisCombat++;
            base.EnergyCost.AddThisCombat(-1);
            //DO NOT use Decrement or Remove, Need receive the applier to trigger ComboPower amount decreased Event by "AfterComboChanged"(IAfterComboChanged Interface).
            await PowerCmd.ModifyAmount(choiceContext, comboP, -1, Owner.Creature, this);
        }
        await CardAttackWithCustomAnim(this, cardPlay).Execute(choiceContext);
    }
}
