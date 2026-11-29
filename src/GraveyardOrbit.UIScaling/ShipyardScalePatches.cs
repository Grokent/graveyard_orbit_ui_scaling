using System;
using System.Reflection;
using GraveyardOrbit.UI;
using HarmonyLib;
using UnityEngine.UIElements;

namespace GraveyardOrbit.UIScaling
{
    /// <summary>
    /// The shipyard rebuilds chunks of its screen from scratch: selecting a
    /// part runs RenderAll, which clears the part shop and creates new labels
    /// at the game's base font size. Until the next periodic sweep those new
    /// labels render at 100%, which reads as the text shrinking for a moment.
    /// Rescale the screen root after every Render* pass so rebuilt text keeps
    /// the chosen scale.
    /// </summary>
    internal static class ShipyardScalePatches
    {
        private static readonly FieldInfo RootField = typeof(ShipyardAccretionScreen)
            .GetField("_root", BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly MethodInfo PostfixMethod = typeof(ShipyardScalePatches)
            .GetMethod(nameof(AfterRender), BindingFlags.Static | BindingFlags.NonPublic);

        internal static void Apply(Harmony harmony)
        {
            try
            {
                if (RootField == null || PostfixMethod == null)
                {
                    UIScalingPlugin.Log?.LogWarning(
                        "Shipyard scaling hooks skipped: screen layout changed");
                    return;
                }

                int patched = 0;
                foreach (MethodInfo method in typeof(ShipyardAccretionScreen).GetMethods(
                    BindingFlags.Instance
                    | BindingFlags.Public
                    | BindingFlags.NonPublic
                    | BindingFlags.DeclaredOnly))
                {
                    if (!method.Name.StartsWith("Render", StringComparison.Ordinal)) continue;
                    if (method.IsAbstract || method.ContainsGenericParameters) continue;

                    try
                    {
                        harmony.Patch(method, postfix: new HarmonyMethod(PostfixMethod));
                        patched++;
                    }
                    catch (Exception ex)
                    {
                        UIScalingPlugin.Log?.LogWarning(
                            "Could not hook shipyard " + method.Name + ": " + ex.Message);
                    }
                }

                UIScalingPlugin.Log?.LogInfo(
                    "Shipyard rebuild rescale hooks: " + patched + " render methods");
            }
            catch (Exception ex)
            {
                UIScalingPlugin.Log?.LogWarning("Shipyard scaling hooks failed: " + ex);
            }
        }

        private static void AfterRender(ShipyardAccretionScreen __instance)
        {
            try
            {
                VisualElement root = RootField?.GetValue(__instance) as VisualElement;
                if (root == null || root.panel == null) return;

                // Apply now so the rebuilt text is already scaled in this
                // frame, then once more on the next Update: a fresh element
                // can resolve its font size only after the panel's style pass.
                UiScale.ApplyTree(root);
                UiScale.RequestApply();
            }
            catch
            {
                // Never let a scaling hiccup interrupt the shipyard.
            }
        }
    }
}
