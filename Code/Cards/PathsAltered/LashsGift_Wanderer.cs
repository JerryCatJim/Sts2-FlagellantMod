using BaseLib.Utils;
using DD2ModConfig.Code.Powers;
using Flagellant.Code.Abstract;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class LashsGift_Wanderer : FlagellantCardModel
{
    // 仅父类 漫游卡牌 可在战斗内生成，其子类变种不可以（按理应该动态判断当前道途，但是CanBeGeneratedInCombat只能静态）
    public override bool CanBeGeneratedInCombat => GetType() == typeof(LashsGift_Wanderer);
    protected override string CardName => "lashs_gift";
    public LashsGift_Wanderer() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithAnimName("Lash");
        WithPower<RegenPower>(4);
        WithStress(2);
        WithPower<AddComboPower>(1, 1);
        WithPower<ComboPower>(1);
        WithKeyword(FlagellantKeywords.Path);
    }
    protected LashsGift_Wanderer(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
        // 里面什么都不写，全交给子类去自定义
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayCardAnim();
        await CommonActions.ApplySelf<RegenPower>(choiceContext, this);
        await CommonActions.ApplySelf<StressPower>(choiceContext, this);
        await CommonActions.ApplySelf<AddComboPower>(choiceContext, this);
    }
}
