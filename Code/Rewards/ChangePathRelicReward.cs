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
#if STS2_AT_LEAST_0_114_0
        : base(relic, player, rngOverride)
#elif STS2_AT_LEAST_0_111_0
        : base(relic, player)
#endif
    {
        //relic.AssertMutable();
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

        // 拾取道途遗物后替换掉第一个旧的道途遗物
        RelicModel? firstToReplace = Player.Relics.FirstOrDefault((RelicModel relic) => relic is PathWanderer && relic != picked);
        if (firstToReplace != null)
        {
            await RelicCmd.Replace(firstToReplace, picked);
        }
        else
        {
            await RelicCmd.Obtain(picked, Player);
        }
        return true;
    }
}
