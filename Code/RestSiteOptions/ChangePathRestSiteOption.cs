using BaseLib.Abstracts;
using Flagellant.Code.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Flagellant.Code.RestSiteOptions;

public sealed class ChangePathRestSiteOption : CustomRestSiteOption
{
    //Baselib's Getter.
    public override string? CustomIconPath => "res://Flagellant/Images/RestSiteOptions/option_change_path.png";

    public override string OptionId => "CHANGE_PATH";

    public override LocString Description
    {
        get
        {
            if (IsEnabled)
            {
                LocString locString = new LocString("rest_site_ui", "OPTION_" + OptionId + ".description");
                //locString.Add("Cards", 2m); //意思是将description里的这个字符串替换为该数字
                //locString.Add("MaxHp", 5m);
                return locString;
            }
            return new LocString("rest_site_ui", "OPTION_" + OptionId + ".descriptionDisabled");
        }
    }

    public override bool IsEnabled => true;

    public ChangePathRestSiteOption(Player owner)
        : base(owner)
    {
    }

    public override async Task<bool> OnSelect()
    {
        //await RewardsCmd.OfferCustom(base.Owner, [new ChangePathRelicReward(Owner)]);
        RelicModel? picked = await RelicSelectCmd.FromChooseARelicScreen(Owner,
            [
                ModelDb.Relic<PathWanderer>().ToMutable(),
                ModelDb.Relic<PathManiac>().ToMutable(),
                ModelDb.Relic<PathExanimate>().ToMutable(),
                ModelDb.Relic<PathScourge>().ToMutable(),
            ]);
        if (picked == null) return false; // 跳过遗物选择则不消耗行动次数

        // 拾取道途遗物后替换掉第一个旧的道途遗物
        RelicModel? firstToReplace = Owner.Relics.FirstOrDefault((RelicModel relic) => relic is PathWanderer && relic != picked);
        if (firstToReplace != null)
        {
            await RelicCmd.Replace(firstToReplace, picked);
        }
        else
        {
            await RelicCmd.Obtain(picked, Owner);
        }
        return true;
    }
}
