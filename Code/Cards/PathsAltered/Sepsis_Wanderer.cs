using BaseLib.Utils;
using Flagellant.Code.Abstract;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class Sepsis_Wanderer : FlagellantCardModel
{
    // 仅父类 漫游卡牌 可在战斗内生成，其子类变种不可以（按理应该动态判断当前道途，但是CanBeGeneratedInCombat只能静态）
    public override bool CanBeGeneratedInCombat => GetType() == typeof(Sepsis_Wanderer);
    protected override string CardName => "sepsis";
    public Sepsis_Wanderer() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithAnimName("Sepsis");
        WithDamage(8, 2);
        WithPoison(4, 2);
        WithHealingPercent(10, 2);
        WithKeyword(CardKeyword.Exhaust);
        WithKeyword(FlagellantKeywords.Path);
    }
    protected Sepsis_Wanderer(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
        // 里面什么都不写，全交给子类去自定义
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NGaseousImpactVfx.Create(cardPlay.Target, new Godot.Color("008000")));  //83eb85
        
        await CardAttackWithCustomAnim(this, cardPlay).Execute(choiceContext);
        await CommonActions.Apply<PoisonPower>(choiceContext, cardPlay.Target, this);
        await CreatureCmd.Heal(Owner.Creature, GetHealingPercentHp());
    }
}
