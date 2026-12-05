using BaseLib.Abstracts;
using DD2ModConfig.Code.Abstract;
using Flagellant.Code.Cards.Basic;
using Flagellant.Code.Extensions;
using Flagellant.Code.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using Flagellant.Code.Config;
using static Flagellant.Code.Config.FlagellantConfig;

namespace Flagellant.Code.Character;

public class Flagellant : PlaceholderCharacterModel, IGetDD2CharacterType
{
    //public override float DeathAnimTime => 0f;

    public const string CharacterId = "Flagellant";
    public override string PlaceholderID => "silent";

    public static readonly Color Color = new Color("808080"); //gray
    // 角色名称颜色
    public override Color NameColor => Color;
    // 能量图标轮廓颜色
    //public override Color EnergyLabelOutlineColor => new Color("0000000D");
    // 地图绘制颜色
    public override Color MapDrawingColor => new Color("008000"); //green

    // 人物性别（男女中立）
    public override CharacterGender Gender => CharacterGender.Masculine;

    // 初始血量
    public override int StartingHp => 80;

    // 人物模型tscn路径。要自定义见下。
    public override string CustomVisualPath => "res://Flagellant/Scenes/Combat/combat_flagellant" + GetPostfixPathString(FlagellantConfig.SkinType) + ".tscn";
    // 篝火休息场景。
    public override string CustomRestSiteAnimPath => "res://Flagellant/Scenes/Restsite/restsite_flagellant" + GetPostfixPathString(FlagellantConfig.SkinType) + ".tscn";
    // 商店人物场景。
    public override string CustomMerchantAnimPath => "res://Flagellant/Scenes/Merchant/merchant_flagellant" + GetPostfixPathString(FlagellantConfig.SkinType) + ".tscn";

    // 卡牌拖尾场景。
    // public override string CustomTrailPath => "res://scenes/vfx/card_trail_ironclad.tscn";
    // 悬浮于继续游戏时的预览的人物头像，历史记录左上角，图鉴头像等图的路径。
    public override string CustomIconTexturePath => "flagellant_icon_small.png".CharacterUiPath();
    // 左上角人物头像,注意要是tscn。
    public override string CustomIconPath => "res://Flagellant/Scenes/flagellant_icon.tscn";
    // 能量表盘tscn路径。要自定义见下。
    //public override string CustomEnergyCounterPath => "res://test/scenes/test_energy_counter.tscn";
    // 多人模式-手指。
    // public override string CustomArmPointingTexturePath => null;
    // 多人模式剪刀石头布-石头。
    // public override string CustomArmRockTexturePath => null;
    // 多人模式剪刀石头布-布。
    // public override string CustomArmPaperTexturePath => null;
    // 多人模式剪刀石头布-剪刀。
    // public override string CustomArmScissorsTexturePath => null;

    // 人物选择背景。
    public override string CustomCharacterSelectBg => "res://Flagellant/Scenes/flagellant_bg.tscn";
    // 人物选择图标。
    public override string CustomCharacterSelectIconPath => "flagellant_select.png".CharacterUiPath();
    // 人物选择图标-锁定状态。
    public override string CustomCharacterSelectLockedIconPath => "flagellant_select_locked.png".CharacterUiPath();
    // 人物选择过渡动画。
    // public override string CustomCharacterSelectTransitionPath => "res://materials/transitions/ironclad_transition_mat.tres";
    // 地图上的角色标记图标、表情轮盘上的角色头像
    public override string CustomMapMarkerPath => "flagellant_map_maker.png".CharacterUiPath();
    // 攻击音效
    // public override string CustomAttackSfx => null;
    // 施法音效
    // public override string CustomCastSfx => null;
    // 死亡音效
    // public override string CustomDeathSfx => null;
    // 角色选择音效
    public override string CharacterSelectSfx => GetRandomSelectedSfx();
    // 过渡音效。这个不能删。
    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

	public override IEnumerable<CardModel> StartingDeck => [
		ModelDb.Card<FlagellantStrike>(),
        ModelDb.Card<FlagellantStrike>(),
        ModelDb.Card<FlagellantStrike>(),
        ModelDb.Card<FlagellantStrike>(),
        ModelDb.Card<FlagellantDefend>(),
        ModelDb.Card<FlagellantDefend>(),
        ModelDb.Card<FlagellantDefend>(),
        ModelDb.Card<FlagellantDefend>(),
        ModelDb.Card<Punish>(),
		ModelDb.Card<Fester>(),
    ];

	public override IReadOnlyList<RelicModel> StartingRelics => 
    [
        ModelDb.Relic<PainBox>(),
        ModelDb.Relic<PathWanderer>()
    ];

	public override CardPoolModel CardPool => ModelDb.CardPool<FlagellantCardPool>();
	public override RelicPoolModel RelicPool => ModelDb.RelicPool<FlagellantRelicPool>();
	public override PotionPoolModel PotionPool => ModelDb.PotionPool<FlagellantPotionPool>();

    private bool _isFirst = true;
    private string _lastSelectedSfx = "";
    private readonly Random _rng = new Random();
    private readonly List<string> _candidates = new List<string>(3);
    private string GetRandomSelectedSfx()  //第一次不出Lash's Gift的音效，且每次的音效与上次不同
    {
        if (_isFirst)
        {
            _isFirst = false;  //按理说应该打完一局游戏后重新设置为true，但真没必要因为这个东西再改ShouldReceiveCombatHook然后监听结束游戏事件了
            _lastSelectedSfx = GetSelectedSfxByIndex(_rng.Next(3)); // 0,1,2
            return _lastSelectedSfx;
        }

        _candidates.Clear();
        for (int i = 0; i < 4; i++)
        {
            string sfx = GetSelectedSfxByIndex(i);
            if (sfx != _lastSelectedSfx)
                _candidates.Add(sfx);
        }
        //防御编程，给予默认元素
        if (_candidates.Count == 0)
            _candidates.Add(GetSelectedSfxByIndex(0));

        _lastSelectedSfx = _candidates[_rng.Next(_candidates.Count)];
        return _lastSelectedSfx;
    }
    private string GetSelectedSfxByIndex(int index)
    {
        switch (index)
        {
            case 0:
                return "res://Flagellant/Sounds/Selected/sfx_flg_suffer_selected.wav";
            case 1:
                return "res://Flagellant/Sounds/Selected/sfx_flg_punish_selected.wav";
            case 2:
                return "res://Flagellant/Sounds/Selected/sfx_flg_necro_selected.wav";
            case 3:
                return "res://Flagellant/Sounds/Selected/sfx_flg_lash_selected.wav";
            default:
                return "";
        }
    }

    public string TryGetCharacterType()
    {
        return "Flagellant";
    }

    private string GetPostfixPathString(SkinTypeEnum skinType)
    {
        return skinType switch
        {
            SkinTypeEnum.Default => "",
            SkinTypeEnum.Exanimate => "_exanimate",
            SkinTypeEnum.Maniac => "_maniac",
            SkinTypeEnum.Scourge => "_scourge",
            SkinTypeEnum.Infernal => "_infernal",
            SkinTypeEnum.Origin => "_origin",
            _ => ""
        };
    }
}
