using BaseLib.Utils;
using DD2ModConfig.Code.Helper;
using DD2ModConfig.Code.Powers;
using Flagellant.Code.Cards.Keywords;
using Flagellant.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flagellant.Code.Cards.PathsAltered;

[Pool(typeof(FlagellantCardPool))]
public class Sepsis_Exanimate : Sepsis_Wanderer
{
    protected override bool ShouldGlowGoldInternal => HasAnyPoisonedEnemy;
    public Sepsis_Exanimate() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithAnimName("Sepsis");
        WithVar("TriggerPoison", 1);
        WithVar("SetHpPercent", 45);
        WithPowerTip<PoisonPower>();
        WithCalculatedVar("CalculatedPoisonDamage", 0,
            ((CardModel myCard, Creature? target) =>
            {
                if (target == null || !target.HasPower<PoisonPower>()) return 0;

                int poisonTimes = 0;
                if (myCard.DynamicVars.TryGetValue("TriggerPoison", out var dynamicVar))
                {
                    poisonTimes = target.HasPower<ComboPower>() ? dynamicVar.IntValue + 1 : dynamicVar.IntValue;
                }
                PoisonPower? pp = target.GetPower<PoisonPower>();
                return pp != null ? PoisonPowerHelper.CalculateTotalDamageByCount(pp, poisonTimes) : 0;
            }
            ));
        WithCostUpgradeBy(-1);
        WithKeyword(CardKeyword.Exhaust);
        WithKeyword(FlagellantKeywords.Path);
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayCardAnim();
        if (cardPlay.Target != null && cardPlay.Target.HasPower<PoisonPower>())
        {
            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NGaseousImpactVfx.Create(cardPlay.Target, new Godot.Color("008000")));  //83eb85

            PoisonPower? PP = cardPlay.Target.GetPower<PoisonPower>();
            int TriggerTimes = (int)(base.DynamicVars["TriggerPoison"]?.BaseValue ?? 0);
            for (int i = 0; i < TriggerTimes; i++)
            {
                if (PP != null && PP.Amount > 0 && cardPlay.Target != null && cardPlay.Target.IsAlive)
                {
                    if (CombatState != null)
                    {
                        //触发中毒之前若逻辑是先造成伤害再减少1层中毒则需要发出中毒触发通知，说明此次伤害是中毒造成的，让死门预测可以正确计算
                        PoisonPowerHelper.BroadcastPoisonBeforeTriggered(CombatState, PP, PP.Amount);
                    }
                    await CreatureCmd.Damage(choiceContext,
                        cardPlay.Target, PP.Amount, ValueProp.Unblockable | ValueProp.Unpowered,
                        null, this, cardPlay);
                    await PowerCmd.Decrement(PP);
                }
            }
        }
        decimal num = Math.Round(Owner.Creature.MaxHp * DynamicVars["SetHpPercent"].BaseValue / 100m, MidpointRounding.AwayFromZero);
        await CreatureCmd.SetCurrentHp(Owner.Creature, num < 1m ? 1m : num);
        //太单薄了，加个特效
        NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NGaseousImpactVfx.Create(Owner.Creature, new Godot.Color("008000")));  //83eb85
    }
}
