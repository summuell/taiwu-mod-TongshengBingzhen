using System.Collections.Generic;
using System.Reflection;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Combat;
using HarmonyLib;

namespace TongshengBingZhenAdjust.Backend;

public static class Patches
{
    private const sbyte BingZhenTemplateId = 74;    // 丙阵 TeammateCommand TemplateId
    private const short TongshengTemplateId = 722;   // 铜生 Character TemplateId

    private static readonly FieldInfo CurrCmdsField = AccessTools.Field(typeof(CombatCharacter), "_currTeammateCommands");
    private static readonly FieldInfo TeammateCommandCdField = AccessTools.Field(typeof(CombatCharacter), "_teammateCommandCd");

    public static void Apply(string modIdStr)
    {
        Harmony.CreateAndPatchAll(typeof(Patches), modIdStr);
    }

    // ==================== 永久持续 ====================

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CombatCharacter), "ReduceTeammateCommandLeftTime")]
    public static bool PreventBingZhenFromExpiring(CombatCharacter __instance)
    {
        if (__instance.ExecutingTeammateCommandConfig != null
            && __instance.ExecutingTeammateCommandConfig.TemplateId == BingZhenTemplateId)
        {
            return false; // 跳过倒计时，效果永不消失
        }
        return true;
    }

    // ==================== 零冷却 ====================

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CombatCharacter), "ResetTeammateCommandCd")]
    public static void ClearBingZhenCooldown(CombatCharacter __instance, int index, ref int cdCount)
    {
        var cmds = (List<sbyte>?)CurrCmdsField.GetValue(__instance);
        if (cmds == null || index < 0 || index >= cmds.Count) return;
        if (cmds[index] == BingZhenTemplateId) cdCount = 0;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CombatCharacter), "InitTeammateCommand")]
    public static void ClearInitialBingZhenCooldown(CombatCharacter __instance)
    {
        var cmds = (List<sbyte>?)CurrCmdsField.GetValue(__instance);
        var cds = (List<CountdownData>?)TeammateCommandCdField.GetValue(__instance);
        if (cmds == null || cds == null) return;

        bool changed = false;
        for (int i = 0; i < cmds.Count && i < cds.Count; i++)
        {
            if (cmds[i] == BingZhenTemplateId && !cds[i].Off)
            {
                cds[i] = CountdownData.Zero;
                changed = true;
            }
        }
        if (changed) TeammateCommandCdField.SetValue(__instance, cds);
    }

    // ==================== 进战斗自动触发 ====================

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CombatDomain), "StartCombat")]
    public static void AutoTriggerOnCombatStart(CombatDomain __instance, DataContext context, ref bool __result)
    {
        if (!__result) return;

        int[] team = __instance.GetSelfTeam();
        if (team == null || team.Length == 0) return;

        for (int i = 0; i < team.Length; i++)
        {
            if (team[i] < 0) continue;
            var combatChar = DomainManager.Combat.GetElement_CombatCharacterDict(team[i]);
            if (combatChar == null) continue;
            if (combatChar.GetCharacter().GetTemplateId() != TongshengTemplateId) continue;

            var cmds = (List<sbyte>?)CurrCmdsField.GetValue(combatChar);
            if (cmds != null)
            {
                int slot = cmds.IndexOf(BingZhenTemplateId);
                if (slot >= 0)
                    __instance.ExecuteTeammateCommand(context, true, slot, team[i]);
            }
            break;
        }
    }
}
