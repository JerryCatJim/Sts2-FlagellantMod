using Flagellant.Code.Config;
using Flagellant.Code.Nodes;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Flagellant.Code.Patches;

[HarmonyPatch(typeof(NCreatureVisuals), "_Ready")]
public static class FlagellantHDRenderPatch
{

    public static void Postfix(NCreatureVisuals __instance)
    {
        // 只对目标角色生效，别让所有角色/怪物都变成 2400x1800
        if (!FlagellantConfig.ShowHigherRender || __instance is not FlagellantNCreatureVisuals)
        {
            return;
        }

        SubViewportContainer? container =
            __instance.GetNodeOrNull<SubViewportContainer>("Visuals/SubViewportContainer");
        SubViewport? viewport = container?.GetNodeOrNull<SubViewport>("SubViewport");

        if (container == null || viewport == null)
        {
            Log.Warn("[Flagellant] Could not find the combat model viewport.", 2);
            return;
        }

        Vector2I size = viewport.Size;
        Vector2I RenderSize = new Vector2I(size.X * 2, size.Y * 2);
        if (size != RenderSize && size.X > 0 && size.Y > 0)
        {
            Transform2D transform = container.GetTransform();

            Vector2 scale = container.Scale * new Vector2(
                (float)size.X / RenderSize.X,
                (float)size.Y / RenderSize.Y
            );

            // 先用更高的分辨率渲染，然后把视图缩放回原容器尺寸
            container.Stretch = false;
            viewport.Size = RenderSize;
            container.Size = RenderSize;
            container.PivotOffset = Vector2.Zero;
            container.Scale = scale;
            container.Position = transform.Origin;

            Log.Info($"[Flagellant] Set combat model viewport to {RenderSize}.", 2);
        }
    }
}