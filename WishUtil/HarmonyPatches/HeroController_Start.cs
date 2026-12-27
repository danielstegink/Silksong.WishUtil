using HarmonyLib;
using System.Collections.Generic;
using WishUtil.Test;

namespace WishUtil.HarmonyPatches
{
    [HarmonyPatch(typeof(HeroController), "Start")]
    public static class HeroController_Start
    {
        [HarmonyPostfix]
        public static void Postfix(HeroController __instance)
        {
            List<string> questNames = PlayerData.instance.QuestCompletionData.GetValidNames();
            //foreach (string questName in questNames)
            //{
            //    WishUtil.instance.Log($"{questName}");
            //}

            // Add quests to Quest Completion database
            foreach (CustomQuest quest in QuestData.quests.Values)
            {
                if (!questNames.Contains(quest.name))
                {
                    QuestCompletionData.Completion data = new QuestCompletionData.Completion()
                    {
                        HasBeenSeen = quest.GiveAtStart,
                        IsAccepted = quest.GiveAtStart,
                        IsCompleted = false,
                        WasEverCompleted = false,
                        CompletedCount = 0,
                    };
                    PlayerData.instance.QuestCompletionData.SetData(quest.name, data);
                    quest.Completion = data;
                    WishUtil.instance.Log($"{quest.name} added to QuestCompletionData (Accepted: {data.IsAccepted}, Completed: {data.IsCompleted})");
                }
                else
                {
                    // If in test mode, reset test quests
                    if (TestData.testMode)
                    {
                        QuestCompletionData.Completion data = new QuestCompletionData.Completion()
                        {
                            HasBeenSeen = quest.GiveAtStart,
                            IsAccepted = quest.GiveAtStart,
                            IsCompleted = false,
                            WasEverCompleted = false,
                            CompletedCount = 0,
                        };

                        if (quest.name.Equals("CatchTest") ||
                            quest.name.Equals("DeliveryTest") ||
                            quest.name.Equals("DonateTest") ||
                            quest.name.Equals("GrandHuntTest") ||
                            quest.name.Equals("GatherTest") ||
                            quest.name.Equals("HuntTest") ||
                            quest.name.Equals("LearnTest") ||
                            quest.name.Equals("SprintTest") ||
                            quest.name.Equals("SteelTest") ||
                            quest.name.Equals("WayfarerTest") ||
                            quest.name.Equals("WitnessTest"))
                        {
                            PlayerData.instance.QuestCompletionData.SetData(quest.name, data);
                            quest.Completion = data;
                            //WishUtil.instance.Log($"QuestCompletionData reset for {quest.name}");
                        }
                    }
                    else
                    {
                        QuestCompletionData.Completion data = PlayerData.instance.QuestCompletionData.GetData(quest.name);
                        WishUtil.instance.Log($"QuestCompletionData found for {quest.name} (Accepted: {data.IsAccepted}, Completed: {data.IsCompleted})");
                    }
                }
            }
        }
    }
}