using BaseLib.Utils;
using Flagellant.Code.Character;
using Flagellant.Code.Helper;
using Flagellant.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Flagellant.Code.Relics;

[Pool(typeof(FlagellantRelicPool))]
public class PathManiac : PathWanderer
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override VariantType PathType => VariantType.Maniac;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<UnyieldingPower>()
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("UnyieldingPowerAmount", 1m)
    ];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner && base.Owner.PlayerCombatState != null && base.Owner.PlayerCombatState.TurnNumber == 1)
        {
            await PowerCmd.Apply<UnyieldingPower>(choiceContext, player.Creature, DynamicVars["UnyieldingPowerAmount"].BaseValue, player.Creature, null);
            Flash();
        }
    }
}