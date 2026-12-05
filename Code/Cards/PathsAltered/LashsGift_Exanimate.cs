using BaseLib.Extensions;
using BaseLib.Utils;
using DD2ModConfig.Code.Powers;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class LashsGift_Exanimate : LashsGift_Wanderer
{
    protected override bool IsPlayable => IsLowHealth();
    protected override bool ShouldGlowGoldInternal => Owner.HasPower<VulnerablePower>() || Owner.HasPower<WeakPower>() || Owner.HasPower<FrailPower>();
    public LashsGift_Exanimate() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithAnimName("Lash");
        WithPowerTip<VulnerablePower>();
        WithPowerTip<WeakPower>();
        WithPowerTip<FrailPower>();
        WithPower<AddComboPower>(1, 1);
        WithPower<ComboPower>(1);
        WithKeyword(CardKeyword.Exhaust, UpgradeType.Remove);
        WithKeyword(FlagellantKeywords.Path);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayCardAnim();
        await CommonActions.ApplySelf<AddComboPower>(choiceContext, this);
        List<PowerModel> OriginalList = new List<PowerModel>()
        {
            cardPlay.Target.GetPower<VulnerablePower>(),
            cardPlay.Target.GetPower<WeakPower>(),
            cardPlay.Target.GetPower<FrailPower>()
        }
        .Where(p => p != null)
        .ToList();

        foreach (PowerModel power in OriginalList)
        {
            await PowerCmd.Remove(power);
        }
    }
}