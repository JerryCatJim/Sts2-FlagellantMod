using BaseLib.Utils;
using DD2ModConfig.Code.Powers;
using Flagellant.Code.Abstract;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Flagellant.Code.Cards.Uncommon;

[Pool(typeof(FlagellantCardPool))]
public class MentalDeviation : FlagellantCardModel
{
    protected override bool ShouldGlowGoldInternal => HasAnyComboMarkedEnemy;
    public MentalDeviation() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
        WithDamage(8, 3);
        WithStress(5);
        WithCards(1);
        WithPower<ComboPower>(1);
        WithAnimName("Necrosis");
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.CombatState == null) return;

        int loopCount = 0;
        foreach(Creature creature in base.CombatState.HittableEnemies)
        {
            if(creature.GetPower<ComboPower>() is ComboPower comboP)
            {
                await PowerCmd.ModifyAmount(choiceContext, comboP, -1, base.Owner.Creature, this);
                loopCount++;
            }
        }
        await CardAttackWithCustomAnim(this, cardPlay).Execute(choiceContext);
        if (loopCount > 0)
        {
            await CommonActions.ApplySelf<StressPower>(choiceContext, this, DynamicVars["StressPower"].BaseValue * loopCount);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.BaseValue * loopCount, base.Owner);
        }
    }
}
