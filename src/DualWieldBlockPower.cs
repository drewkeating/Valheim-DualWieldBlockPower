using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Jotunn.Utils;

namespace DualWieldBlockPower
{
    public enum Toggle
    {
        Off = 0,
        On = 1
    }

    // Dual Wield puts the second one-handed weapon in the left hand. The game blocks with the left-hand item
    // only (Humanoid.GetCurrentBlocker), so the right-hand weapon's block power is ignored. This companion adds
    // it: while blocking with two dual-wielded weapons, block power = (left + right) x a configurable percentage.
    [BepInPlugin(PluginGuid, "Dual Wield Block Power", "1.0.0")]
    [BepInDependency("org.bepinex.plugins.dualwield", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    [NetworkCompatibility(CompatibilityLevel.VersionCheckOnly, VersionStrictness.None)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "scooby_drew902.valheim.dualwieldblockpower";

        private static ConfigEntry<Toggle> enabledCfg;
        private static ConfigEntry<Toggle> logCfg;
        private static BepInEx.Logging.ManualLogSource log;
        private static readonly Dictionary<Skills.SkillType, ConfigEntry<float>> percent = new Dictionary<Skills.SkillType, ConfigEntry<float>>();
        private static Humanoid blocking;
        private static readonly AccessTools.FieldRef<Humanoid, ItemDrop.ItemData> leftRef = AccessTools.FieldRefAccess<Humanoid, ItemDrop.ItemData>("m_leftItem");
        private static readonly AccessTools.FieldRef<Humanoid, ItemDrop.ItemData> rightRef = AccessTools.FieldRefAccess<Humanoid, ItemDrop.ItemData>("m_rightItem");
        private Harmony harmony;

        private void Awake()
        {
            enabledCfg = Config.Bind("1 - General", "Enabled", Toggle.On,
                new ConfigDescription("If on, two dual-wielded weapons add their block power together when blocking. Server-synced: if the server has this mod, its value is used and only admins can change it.", null, new ConfigurationManagerAttributes { IsAdminOnly = true }));
            logCfg = Config.Bind("1 - General", "Log details", Toggle.Off, "If on, every block with two dual-wielded weapons logs the left and right block power and the result.");
            log = Logger;
            Bind("2 - Axes", Skills.SkillType.Axes, "Axes");
            Bind("2 - Clubs", Skills.SkillType.Clubs, "Clubs");
            Bind("2 - Knives", Skills.SkillType.Knives, "Knives");
            Bind("2 - Swords", Skills.SkillType.Swords, "Swords");

            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(Plugin));
            Logger.LogInfo("Dual Wield Block Power 1.0.0 loaded.");
        }

        private void Bind(string section, Skills.SkillType skill, string name)
        {
            percent[skill] = Config.Bind(section, "Block power", 80f, new ConfigDescription(
                "The block power when dual wielding " + name + ", as a percentage of the two weapons' block power added together. 100 = both added in full (e.g. two 39 swords = 78), 0 = the left weapon's own block power only.",
                new AcceptableValueRange<float>(0f, 200f), new ConfigurationManagerAttributes { IsAdminOnly = true }));
        }

        private void OnDestroy()
        {
            if (harmony != null) harmony.UnpatchSelf();
        }

        [HarmonyPatch(typeof(Humanoid), "BlockAttack")]
        [HarmonyPrefix]
        private static void BlockPrefix(Humanoid __instance)
        {
            blocking = __instance;
        }

        [HarmonyPatch(typeof(Humanoid), "BlockAttack")]
        [HarmonyFinalizer]
        private static void BlockFinalizer()
        {
            blocking = null;
        }

        [HarmonyPatch(typeof(ItemDrop.ItemData), nameof(ItemDrop.ItemData.GetBlockPower), typeof(int), typeof(float))]
        [HarmonyPostfix]
        private static void BlockPowerPostfix(ItemDrop.ItemData __instance, int quality, float skillFactor, ref float __result)
        {
            if (blocking == null || enabledCfg.Value != Toggle.On) return;
            ItemDrop.ItemData left = leftRef(blocking);
            ItemDrop.ItemData right = rightRef(blocking);
            if (left == null || right == null || !ReferenceEquals(left, __instance)) return;
            if (left.m_shared.m_itemType != ItemDrop.ItemData.ItemType.OneHandedWeapon ||
                right.m_shared.m_itemType != ItemDrop.ItemData.ItemType.OneHandedWeapon) return;
            if (left.m_shared.m_skillType != right.m_shared.m_skillType) return;
            ConfigEntry<float> entry;
            if (!percent.TryGetValue(left.m_shared.m_skillType, out entry)) return;
            float own = __result;
            float other = right.GetBlockPower(right.m_quality, skillFactor);
            __result = (own + other) * entry.Value / 100f;
            if (logCfg.Value == Toggle.On) log.LogInfo("Block: left " + left.m_shared.m_name + " " + own.ToString("0.0") + " + right " + right.m_shared.m_name + " " + other.ToString("0.0") + " x " + entry.Value + "% = " + __result.ToString("0.0"));
        }
    }
}



