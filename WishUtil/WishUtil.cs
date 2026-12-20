using BepInEx;
using HarmonyLib;
using UnityEngine;
using WishUtil.Test;

namespace WishUtil;

[BepInAutoPlugin(id: "io.github.danielstegink.wishutil")]
[BepInDependency("org.silksong-modding.i18n")]
public partial class WishUtil : BaseUnityPlugin
{
    internal static WishUtil instance;

    private void Awake()
    {
        // Put your initialization logic here
        instance = this;

        Log($"Plugin {Name} ({Id}) has loaded!");
    }

    private void Start()
    {
        Harmony harmony = new Harmony(Id);
        harmony.PatchAll();

        GetQuestType.BuildQuestTypes();
        Log("Quest Type templates constructed");

        if (TestData.testMode)
        {
            TestData.deliveryTest = ScriptableObject.CreateInstance<DeliveryTest>();
            QuestData.AddQuest(TestData.deliveryTest);
            TestData.donateTest = ScriptableObject.CreateInstance<DonateTest>();
            QuestData.AddQuest(TestData.donateTest);
            TestData.gatherTest = ScriptableObject.CreateInstance<GatherTest>();
            QuestData.AddQuest(TestData.gatherTest);
            TestData.grandHuntTest = ScriptableObject.CreateInstance<GrandHuntTest>();
            QuestData.AddQuest(TestData.grandHuntTest);
            TestData.huntTest = ScriptableObject.CreateInstance<HuntTest>();
            QuestData.AddQuest(TestData.huntTest);
            TestData.learnTest = ScriptableObject.CreateInstance<LearnTest>();
            QuestData.AddQuest(TestData.learnTest);
            TestData.sprintTest = ScriptableObject.CreateInstance<SprintTest>();
            QuestData.AddQuest(TestData.sprintTest);
            TestData.steelTest = ScriptableObject.CreateInstance<SteelTest>();
            QuestData.AddQuest(TestData.steelTest);
            TestData.wayfarerTest = ScriptableObject.CreateInstance<WayfarerTest>();
            QuestData.AddQuest(TestData.wayfarerTest);
            TestData.witnessTest = ScriptableObject.CreateInstance<WitnessTest>();
            QuestData.AddQuest(TestData.witnessTest);
            TestData.catchTest = ScriptableObject.CreateInstance<CatchTest>();
            QuestData.AddQuest(TestData.catchTest);
        }
    }

    /// <summary>
    /// Shared logger for external classes
    /// </summary>
    /// <param name="message"></param>
    internal void Log(string message)
    {
        Logger.LogInfo(message);
    }
}