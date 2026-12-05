using BaseLib.Extensions;
using BaseLib.Utils;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class Sepsis_Maniac : Sepsis_Wanderer
{
    protected override bool ShouldGlowGoldInternal => Owner.HasPower<VulnerablePower>() || Owner.HasPower<WeakPower>() || Owner.HasPower<FrailPower>();
    public Sepsis_Maniac() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithAnimName("Sepsis");
        WithPowerTip<VulnerablePower>();
        WithPowerTip<WeakPower>();
        WithPowerTip<FrailPower>();
        WithHealingPercent(20, 5);
        WithKeyword(CardKeyword.Exhaust);
        WithKeyword(FlagellantKeywords.Path);
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await PlayCardAnim();
        List<PowerModel> OriginalList = new List<PowerModel>()
        {
            Owner.Creature.GetPower<VulnerablePower>(),
            Owner.Creature.GetPower<WeakPower>(),
            Owner.Creature.GetPower<FrailPower>()
        }
        .Where(p => p != null)
        .ToList();

        foreach (PowerModel power in OriginalList)
        {
            PowerModel myPower = (PowerModel)power.MutableClone();
            await PowerCmd.Apply(choiceContext, myPower, cardPlay.Target, power.Amount, base.Owner.Creature, this);
        }
        foreach (PowerModel power in OriginalList)
        {
            await PowerCmd.Remove(power);
        }
        await CreatureCmd.Heal(Owner.Creature, GetHealingPercentHp());
    }
}
