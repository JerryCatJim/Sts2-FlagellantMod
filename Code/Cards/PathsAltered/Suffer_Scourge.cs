using BaseLib.Utils;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using Flagellant.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class Suffer_Scourge : Suffer_Wanderer
{
    public Suffer_Scourge() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithAnimName("Suffer");
        WithPower<MoreMorePower>(1);
        WithPower<BlackBloodPower>(1);
        WithCostUpgradeBy(-1);
        WithKeyword(FlagellantKeywords.Path);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayCardAnim();
        await CommonActions.ApplySelf<MoreMorePower>(choiceContext, this);
        await CommonActions.ApplySelf<BlackBloodPower>(choiceContext, this);
    }
}
