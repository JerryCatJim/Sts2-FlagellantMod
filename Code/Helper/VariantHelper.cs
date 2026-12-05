using Flagellant.Code.Cards.Common;
using Flagellant.Code.Cards.PathsAltered;
using Flagellant.Code.Cards.Rare;
using Flagellant.Code.Cards.Uncommon;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace Flagellant.Code.Helper;

public enum VariantType
{
    Wanderer,  // 漫游者（基础）
    Maniac,    // 狂人
    Exanimate, // 躯壳
    Scourge    // 天灾
}

public class CardFamily
{
    // 核心数据存储：变体类型 -> 卡牌Id
    public Dictionary<VariantType, ModelId> Variants { get; } = new();

    public CardFamily(ModelId? wandererId, ModelId? maniacId, ModelId? exanimateId, ModelId? scourgeId)
    {
        if (wandererId != null) Variants[VariantType.Wanderer] = wandererId;
        if (maniacId != null) Variants[VariantType.Maniac] = maniacId;
        if (exanimateId != null) Variants[VariantType.Exanimate] = exanimateId;
        if (scourgeId != null) Variants[VariantType.Scourge] = scourgeId;
    }

    public CardModel? GetVariant(Player? player, VariantType type)
    {
        if (player == null) return null;

        ModelId? cardId = null;
        Variants.TryGetValue(type, out cardId);
        if (cardId == null) return null;

        CardModel canonical = ModelDb.GetById<CardModel>(cardId);
        ICardScope? scope = player.Creature.CombatState != null && CombatManager.Instance.IsInProgress
            ? (ICardScope)player.Creature.CombatState
            : player.RunState;

        return scope?.CreateCard(canonical, player);  // 可变的实例
    }
    public bool HasVariant(VariantType type)
    {
        return Variants.TryGetValue(type, out var cardId);
    }
}

public static class VariantHelper
{
    // 注意，声明卡牌时，必须每个列表的卡牌顺序都严格对应，而且缺失的卡牌位置需要用null占位而不能直接跳过，否则导致注册错位
    public static readonly IEnumerable<ModelId> WandererCards =
    [
        ModelDb.Card<LashsGift_Wanderer>().Id,
        ModelDb.Card<Deathless_Wanderer>().Id,
        ModelDb.Card<AcidRain_Wanderer>().Id,
        ModelDb.Card<Sepsis_Wanderer>().Id
    ];

    public static readonly IEnumerable<ModelId> ManiacCards =
    [
        ModelDb.Card<LashsGift_Maniac>().Id,
        null,
        ModelDb.Card<AcidRain_Maniac>().Id,
        ModelDb.Card<Sepsis_Maniac>().Id
    ];

    public static readonly IEnumerable<ModelId> ExanimateCards =
    [
        ModelDb.Card<LashsGift_Exanimate>().Id,
        null,
        ModelDb.Card<AcidRain_Exanimate>().Id,
        ModelDb.Card<Sepsis_Exanimate>().Id
    ];

    public static readonly IEnumerable<ModelId> ScourgeCards =
    [
        ModelDb.Card<LashsGift_Scourge>().Id,
        ModelDb.Card<Deathless_Scourge>().Id,
        null,
        ModelDb.Card<Sepsis_Scourge>().Id
    ];

    private static readonly Dictionary<ModelId, CardFamily> LookupTable;

    // 静态构造函数：在类被首次加载时执行一次，不需要你手动注册
    static VariantHelper()
    {
        // 某一张卡牌对应的所有变体
        LookupTable = new Dictionary<ModelId, CardFamily>();

        // 转成数组以便通过索引对齐
        var wanderers = WandererCards.ToArray();
        var maniacs = ManiacCards.ToArray();
        var exanimates = ExanimateCards.ToArray();
        var scourges = ScourgeCards.ToArray();

        // 找到最大的长度，防止某个集合漏写了卡导致越界
        int maxLength = Math.Max(Math.Max(wanderers.Length, maniacs.Length),
                                 Math.Max(exanimates.Length, scourges.Length));

        if (wanderers.Length != maxLength || maniacs.Length != maxLength ||
            exanimates.Length != maxLength || scourges.Length != maxLength)
        {
            Log.Error("[Flagellant_VariantHelper] 变体数组长度不一致！你可能漏写了 null 占位符，这会导致后续卡牌全部错位！");
        }

        for (int i = 0; i < maxLength; i++)
        {
            // 按索引取卡（如果某个集合没这么长，就填 null）
            var family = new CardFamily(
                i < wanderers.Length ? wanderers[i] : null,
                i < maniacs.Length ? maniacs[i] : null,
                i < exanimates.Length ? exanimates[i] : null,
                i < scourges.Length ? scourges[i] : null
            );

            // 遍历 family 里的字典，把所有的变体都指向这个家族
            // 这样就不需要 CardFamily 暴露一堆属性了，代码更干净
            foreach (var card in family.Variants.Values)
            {
                if (card != null)
                {
                    LookupTable[card] = family;
                }
            }
        }
    }

    // === 查询入口：网状直达 ===
    // 输入任意变体 sourceCard，和目标类型 targetType
    public static CardModel? Convert(CardModel sourceCard, VariantType targetType)
    {
        if (sourceCard == null || IsExactlyPathCard(sourceCard, targetType))
            return null;

        if (LookupTable.TryGetValue(sourceCard.Id, out var family))
        {
            // 如果找到了目标变体，返回它；如果没找到（是 null），就返回 null
            return family.GetVariant(sourceCard.Owner, targetType);
        }
        return null;
    }
    public static bool HasVariant(CardModel sourceCard, VariantType targetType)
    {
        if (sourceCard != null && LookupTable.TryGetValue(sourceCard.Id, out var family))
        {
            return family.HasVariant(targetType);
        }
        return false;
    }

    //卡牌是否为传入道途类型的变体卡牌
    public static bool IsExactlyPathCard(CardModel sourceCard, VariantType selectedType)
    {
        if (sourceCard != null && LookupTable.TryGetValue(sourceCard.Id, out var family))
        {
            // 找到目标变体的 Id，看看是不是和传入的卡牌 Id 一样
            if (family.Variants.TryGetValue(selectedType, out var expectedId))
            {
                return expectedId == sourceCard.Id;
            }
        }
        return false;
    }

    //是否是"除了传入道途"的道途变体卡牌
    public static bool IsOtherPathCard(CardModel card, params VariantType[] excludeTypes)
    {
        if (card == null) return false;

        // 如果没指定要排除 Wanderer，且卡在 Wanderer 里，保留 (即不注释)
        if (!excludeTypes.Contains(VariantType.Wanderer) && VariantHelper.WandererCards.Contains(card.Id))
            return true;

        if (!excludeTypes.Contains(VariantType.Maniac) && VariantHelper.ManiacCards.Contains(card.Id))
            return true;

        if (!excludeTypes.Contains(VariantType.Exanimate) && VariantHelper.ExanimateCards.Contains(card.Id))
            return true;

        if (!excludeTypes.Contains(VariantType.Scourge) && VariantHelper.ScourgeCards.Contains(card.Id))
            return true;

        return false;
    }
}