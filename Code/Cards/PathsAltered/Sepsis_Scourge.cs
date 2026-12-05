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
public class Sepsis_Scourge : Sepsis_Wanderer
{
    protected override bool ShouldGlowGoldInternal => HasAnyComboMarkedEnemy;
    protected override bool IsPlayable => HasAnyPoisonedEnemy;
    public Sepsis_Scourge() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithAnimName("Sepsis");
        WithVar("TriggerPoison", 2, 1);
        WithPowerTip<PoisonPower>();
        WithPower<ComboPower>(1);  //要注册过这个类型的值 才能在Formatter中正确解析{ComboPower:{comboIcons()}}等类似的格式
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
        WithKeyword(FlagellantKeywords.Path);
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayCardAnim();
        if (cardPlay.Target != null && cardPlay.Target.HasPower<PoisonPower>())
        {
            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NGaseousImpactVfx.Create(cardPlay.Target, new Godot.Color("008000")));  //83eb85

            PoisonPower? PP = cardPlay.Target.GetPower<PoisonPower>();
            int TriggerTimes = (int)(base.DynamicVars["TriggerPoison"]?.BaseValue ?? 0) + (cardPlay.Target.HasPower<ComboPower>() ? 1 : 0);
            if (cardPlay.Target.GetPower<ComboPower>() is ComboPower comboP)
            {
                await PowerCmd.ModifyAmount(choiceContext, comboP, -1, Owner.Creature, this);
            }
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
    }
}
