namespace WishUtil.Test
{
    internal class CatchTest : TestQuest
    {
        public override bool GiveAtStart => false;

        public override QuestType QuestType => GetQuestType.GetType(QuestTypeEnum.Catch);

        public CatchTest() : base("CatchTest")
        {
        }
    }
}