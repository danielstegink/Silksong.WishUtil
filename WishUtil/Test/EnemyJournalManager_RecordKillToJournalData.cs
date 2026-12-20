using HarmonyLib;

namespace WishUtil.Test
{
    [HarmonyPatch(typeof(EnemyJournalManager), "RecordKillToJournalData")]
    public static class EnemyJournalManager_RecordKillToJournalData
    {
        [HarmonyPostfix]
        public static void Postfix()
        {
            if (!TestData.testMode)
            {
                return;
            }

            TestData.killCount++;

            if (TestData.killCount > 2)
            {
                AcceptQuest(TestData.deliveryTest);
                AcceptQuest(TestData.donateTest);
                AcceptQuest(TestData.gatherTest);
                AcceptQuest(TestData.grandHuntTest);
                AcceptQuest(TestData.huntTest);
                AcceptQuest(TestData.learnTest);
                AcceptQuest(TestData.sprintTest);
                AcceptQuest(TestData.steelTest);
                AcceptQuest(TestData.wayfarerTest);
                AcceptQuest(TestData.witnessTest);
                AcceptQuest(TestData.catchTest);
            }

            if (TestData.killCount > 4)
            {
                TestData.deliveryTest.Complete();
            }

            if (TestData.killCount > 5)
            {
                TestData.donateTest.Complete();
            }

            if (TestData.killCount > 6)
            {
                TestData.gatherTest.Complete();
            }

            if (TestData.killCount > 7)
            {
                TestData.grandHuntTest.Complete();
            }

            if (TestData.killCount > 8)
            {
                TestData.huntTest.Complete();
            }

            if (TestData.killCount > 9)
            {
                TestData.learnTest.Complete();
            }

            if (TestData.killCount > 10)
            {
                TestData.sprintTest.Complete();
            }

            if (TestData.killCount > 11)
            {
                TestData.steelTest.Complete();
            }

            if (TestData.killCount > 12)
            {
                TestData.wayfarerTest.Complete();
            }

            if (TestData.killCount > 13)
            {
                TestData.witnessTest.Complete();
            }

            if (TestData.killCount > 14)
            {
                TestData.catchTest.Complete();
            }
        }

        /// <summary>
        /// Triggers acceptance of the test quest (if applicable)
        /// </summary>
        /// <param name="testQuest"></param>
        private static void AcceptQuest(TestQuest testQuest)
        {
            if (!testQuest.IsAccepted)
            {
                testQuest.Accept();
            }
            else if (!testQuest.IsCompleted)
            {
                testQuest.Update();
            }
        }
    }
}