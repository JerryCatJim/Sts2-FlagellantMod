using BaseLib.Utils;
using Flagellant.Code.Abstract;
using Flagellant.Code.Character;
using Flagellant.Code.Extensions;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;

namespace Flagellant.Code.Relics;

[Pool(typeof(FlagellantRelicPool))]
public class PathChangeDisplayer : FlagellantRelicModel
{
    public override RelicRarity Rarity => RelicRarity.None;
    /*protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..HoverTipFactory.FromRelic<PathWanderer>(),
        ..HoverTipFactory.FromRelic<PathManiac>(),
        ..HoverTipFactory.FromRelic<PathExanimate>(),
        ..HoverTipFactory.FromRelic<PathScourge>(),
    ];*/

    protected override string BigIconPath => "path_wanderer.png".RelicImagePath();

    protected override string PackedIconOutlinePath => "path_wanderer_outline.png".RelicImagePath();
}