using BaseLib.Utils;
using Flagellant.Code.Abstract;
using Flagellant.Code.Character;
using Flagellant.Code.Helper;
using Flagellant.Code.RestSiteOptions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace Flagellant.Code.Relics;

[Pool(typeof(FlagellantRelicPool))]
public class PathWanderer : FlagellantRelicModel
{
    public override bool HasUponPickupEffect => true;
    public override bool IsStackable => true;  //遗物可以在本局游戏重复出现
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public virtual VariantType PathType => VariantType.Wanderer;

    private bool IsOtherPathCard(CardModel card)
    {
        return VariantHelper.IsOtherPathCard(card, PathType);
    }
    private bool IsNotWandererPathCard(CardModel card)
    {
        return VariantHelper.IsOtherPathCard(card, VariantType.Wanderer);
    }
    private bool IsWandererPathCard(CardModel card)
    {
        return card != null && VariantHelper.WandererCards.Contains(card.Id);
    }

    public override async Task AfterObtained()
    {
        //所有道途的父类。拾取道途遗物后移除所有其他道途遗物保证唯一性。
        List<RelicModel> PathRelics = Owner.Relics.Where((RelicModel relic) => relic is PathWanderer && relic != this).ToList();
        foreach (var pathRelicModel in PathRelics)
        {
            await RelicCmd.Remove(pathRelicModel);
        }

        if (FlagellantHelper.CheckIsTheLastPathRelic(Owner, this))
        {
            //把其他所有道途变体的对应卡牌变化为本道途对应卡牌
            List<CardModel> cards = PileType.Deck.GetPile(Owner).Cards.Where((CardModel card) => IsOtherPathCard(card)).ToList();
            //一般不会战斗内直接获取到道途遗物，做个兜底
            if (Owner.Creature.CombatState != null && CombatManager.Instance.IsInProgress)
            {
                var drawPileCards = PileType.Draw.GetPile(Owner).Cards.Where(card => IsOtherPathCard(card)).ToList();
                var handPileCards = PileType.Hand.GetPile(Owner).Cards.Where(card => IsOtherPathCard(card)).ToList();
                var discardPileCards = PileType.Discard.GetPile(Owner).Cards.Where(card => IsOtherPathCard(card)).ToList();
                var exhaustPileCards = PileType.Exhaust.GetPile(Owner).Cards.Where(card => IsOtherPathCard(card)).ToList();

                cards.AddRange(drawPileCards);
                cards.AddRange(handPileCards);
                cards.AddRange(discardPileCards);
                cards.AddRange(exhaustPileCards);
            }
            foreach (CardModel? card in cards)
            {
                if (card == null) continue;

                //若初始卡牌已经是非漫游者的变体，但是没有目标类型的变体，则转换回漫游者类型
                VariantType targetVariantType = !VariantHelper.HasVariant(card, PathType) && IsNotWandererPathCard(card) ? VariantType.Wanderer : PathType;
                CardModel? targetCard = VariantHelper.Convert(card, targetVariantType);
                //若目标变体类型与初始卡牌变体类型相同则返回null，应无事发生
                if (targetCard != null && targetCard.IsMutable)
                {
                    if (card.IsUpgraded)
                    {
                        CardCmd.Upgrade(targetCard);
                    }
                    await CardCmd.Transform(card, targetCard);
                }
            }
        }
    }
    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card == null || card.Owner != base.Owner)
        {
            return;
        }
        if (card.Owner != Owner || !FlagellantHelper.CheckIsTheLastPathRelic(Owner, this))
        {
            return;
        }
        CardPile? pile = card.Pile;
        if (pile != null && pile.Type == PileType.Deck)
        {
            //把其他所有道途变体的对应卡牌变化为本道途对应卡牌
            if (IsOtherPathCard(card))
            {
                //若初始卡牌已经是非漫游者的变体，但是没有目标类型的变体，则转换回漫游者类型
                VariantType targetVariantType = !VariantHelper.HasVariant(card, PathType) && IsNotWandererPathCard(card) ? VariantType.Wanderer : PathType;
                CardModel? targetCard = VariantHelper.Convert(card, targetVariantType);
                if (targetCard != null && targetCard.IsMutable)
                {
                    if (card.IsUpgraded)
                    {
                        CardCmd.Upgrade(targetCard);
                    }
                    await CardCmd.Transform(card, targetCard);
                }
            }
        }
    }
    // 这段代码本来是处理战斗内生成了非当前道途的 道途卡牌 时，将其再变形的，但是在处理 费用迁移 时没什么好办法
    // 所以直接决定把所有道途变种卡牌设置为 CanBeGeneratedInCombat = false，然后也删除了这段变形后处理
    /*public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        //本来想给每个具体的变体卡（包括漫游者）设置 CanBeGeneratedInCombat 条件的
        //但是条件里用到了Owner.Relics，在查询时Owner.getter触发了AssertMutable断言，因为卡牌此时不是实例
        //所以改为生成后再兜底转换了，没有真正提前去除 会导致道途牌整体生成概率偏高
        if (creator == Owner && IsOtherPathCard(card))
        {
            //若初始卡牌已经是非漫游者的变体，但是没有目标类型的变体，则转换回漫游者类型
            VariantType targetVariantType = !VariantHelper.HasVariant(card, PathType) && IsNotWandererPathCard(card) ? VariantType.Wanderer : PathType;
            CardModel? targetCard = VariantHelper.Convert(card, targetVariantType);
            if (targetCard != null && targetCard.IsMutable)
            {
                if (card.IsUpgraded)
                {
                    CardCmd.Upgrade(targetCard);
                }
                await CardCmd.Transform(card, targetCard);
            }
        }
    }*/
    public override CardCreationOptions ModifyCardRewardCreationOptions(Player player, CardCreationOptions options)
    {
        if (player != Owner || !FlagellantHelper.CheckIsTheLastPathRelic(Owner, this))
        {
            return options;
        }
        //过滤除天灾道途外的所有变体（包括原版漫游者）
        //注意，这个过滤器是白名单，要保留所有符合条件的卡
        //若漫游者版本的卡没有当前道途的变体，也要保留
        Func<CardModel, bool>? originalFilter = options.CardPoolFilter;
        return options.WithFilter((CardModel card) =>
        {
            // 1. 先尊重游戏原本的要求（比如天降芝士事件，会限定卡牌稀有度为Common）
            if (originalFilter != null && !originalFilter(card))
                return false;

            // 2. 再实现自定义的道途规则（白名单）
            return !IsOtherPathCard(card) ||
                   (IsWandererPathCard(card) && !VariantHelper.HasVariant(card, PathType));
        });
    }
    public override IEnumerable<CardModel> ModifyMerchantCardPool(Player player, IEnumerable<CardModel> options)
    {
        if (player != Owner || !FlagellantHelper.CheckIsTheLastPathRelic(Owner, this))
        {
            return options;
        }
        //过滤除天灾道途外的所有变体（包括原版漫游者）
        //若漫游者版本的卡没有当前道途的变体，不要过滤
        IEnumerable<CardModel> FilterList = options.Where((CardModel card) =>
            IsOtherPathCard(card) &&
            !(IsWandererPathCard(card) && !VariantHelper.HasVariant(card, PathType))).ToList();
        return options.Except(FilterList);
    }
    // 在火堆增加切换道途选项
    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player != base.Owner)
        {
            return false;
        }
        options.Add(new ChangePathRestSiteOption(player));
        return true;
    }
}