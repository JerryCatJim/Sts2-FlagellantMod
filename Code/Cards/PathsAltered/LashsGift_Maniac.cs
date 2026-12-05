using BaseLib.Utils;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class LashsGift_Maniac : LashsGift_Wanderer
{
    public LashsGift_Maniac() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithAnimName("Lash");
        WithPower<RegenPower>(5, 1);
        WithKeyword(FlagellantKeywords.Path);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayCardAnim();
        await CommonActions.ApplySelf<RegenPower>(choiceContext, this);
    }
}