using BaseLib.Utils;
using Flagellant.Code.Abstract;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class Deathless_Wanderer : FlagellantCardModel
{
    // 仅父类 漫游卡牌 可在战斗内生成，其子类变种不可以（按理应该动态判断当前道途，但是CanBeGeneratedInCombat只能静态）
    public override bool CanBeGeneratedInCombat => GetType() == typeof(Deathless_Wanderer);
    protected override string CardName => "deathless";
    public Deathless_Wanderer() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithAnimName("Deathless");
        WithLossPercent(8);
        WithHealingPercent(15, 5);
        WithKeyword(FlagellantKeywords.Path);
    }
    protected Deathless_Wanderer(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
        // 里面什么都不写，全交给子类去自定义
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayCardAnim();
        await CreatureCmd.Damage(choiceContext, Owner.Creature, GetLossPercentHp(), ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        await CreatureCmd.Heal(base.Owner.Creature, GetHealingPercentHp());
    }
}
