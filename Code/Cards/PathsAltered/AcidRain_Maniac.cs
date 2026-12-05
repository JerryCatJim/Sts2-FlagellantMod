using BaseLib.Utils;
using DD2ModConfig.Code.Powers;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class AcidRain_Maniac : AcidRain_Wanderer
{
    protected override bool ShouldGlowGoldInternal => false;
    public AcidRain_Maniac() : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
        WithDamage(6, 3);
        WithPower<WeakPower>(1, 1);
        WithStress(1, 1);
        WithAnimName("AcidRain");
        WithPower<ComboPower>(1);  //要注册过这个类型的值 才能在Formatter中正确解析{ComboPower:{comboIcons()}}等类似的格式
        WithKeyword(FlagellantKeywords.Path);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.CombatState == null) return;

        await CardAttackWithCustomAnim(this, cardPlay).Execute(choiceContext);
        foreach (Creature hittableEnemy in base.CombatState.HittableEnemies)
        {
            await CommonActions.Apply<WeakPower>(choiceContext, hittableEnemy, this);
            if (base.IsUpgraded)
            {
                await CommonActions.Apply<ComboPower>(choiceContext, hittableEnemy, this);
            }
        }
        await CommonActions.ApplySelf<StressPower>(choiceContext, this);
    }
}
