using Flagellant.Code.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rewards;

namespace Flagellant.Code.Rewards;

public class ChangePathRelicReward : RelicReward
{
    public ChangePathRelicReward(Player player)
        : this(ModelDb.Relic<PathChangeDisplayer>().ToMutable(), player, null)
    {

    }
    public ChangePathRelicReward(RelicModel relic, Player player, Rng? rngOverride = null)
        : base(relic, player, rngOverride)
    {
        relic.AssertMutable();
    }

    protected override async Task<bool> OnSelect()
    {
        RelicModel? picked = await RelicSelectCmd.FromChooseARelicScreen(Player,
            [
                ModelDb.Relic<PathWanderer>().ToMutable(),
                ModelDb.Relic<PathManiac>().ToMutable(),
                ModelDb.Relic<PathExanimate>().ToMutable(),
                ModelDb.Relic<PathScourge>().ToMutable(),
            ]);
        if (picked == null) return false;      // 取消就整条奖励不变，继续待取
        await RelicCmd.Obtain(picked, Player);  // 选中就发奖
        return true;
    }
}
