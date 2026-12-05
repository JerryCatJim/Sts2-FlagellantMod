using BaseLib.Utils;
using DD2ModConfig.Code.Powers;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class Deathless_Scourge : Deathless_Wanderer
{
    public Deathless_Scourge() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithAnimName("Deathless");
        WithHealingPercent(35, 5);
        WithPowerTip<StressPower>();
        WithKeyword(CardKeyword.Exhaust, UpgradeType.None);
        WithKeyword(FlagellantKeywords.Path);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayCardAnim();
        if (base.Owner.Creature.GetPower<StressPower>() is StressPower SP)
        {
            await PowerCmd.ModifyAmount(choiceContext, SP, -SP.Amount, Owner.Creature, this);
        }
        await CreatureCmd.Heal(Owner.Creature, GetHealingPercentHp());
    }
}
