using System.Reflection;
using NUnit.Framework;
using static PhisGo.Tests.PlayMode.EmailTestSupport;

namespace PhisGo.Tests.PlayMode
{
    // Tests GameData.Initialize()
    public class GameDataInitializeTests
    {
        private const int NO_EMAIL_SELECTED = -1;
        private GameDataSnapshot originalGameData;

        // Save GameData before each test
        [SetUp]
        public void SetUp()
        {
            originalGameData = new GameDataSnapshot();
        }

        // Restore GameData after each test
        [TearDown]
        public void TearDown()
        {
            originalGameData.Restore();
        }

        // Invoke private static GameData.Initialize()
        private static void InvokeInitialize()
        {
            var method = typeof(GameData).GetMethod(
                "Initialize",
                BindingFlags.Static | BindingFlags.NonPublic
            );
            method?.Invoke(null, null);
        }

        // Resets selected index to -1 and assigns SCAM or SAFE to all emails
        [Test]
        public void Initialize_ResetsSelectionAndPopulatesValidStatuses(
            [Values(0, 2, 4)] int startingIndex)
        {
            GameData.updateCurrentEmailIndex(startingIndex);

            InvokeInitialize();

            Assert.AreEqual(NO_EMAIL_SELECTED, GameData.getCurrentEmailIndex(),
                "Initialize should reset currentEmailIndex to -1");

            for (int i = 0; i < GameData.NUM_EMAILS; i++)
            {
                int status = GameData.getEmailStatus(i);
                Assert.That(status, Is.EqualTo(SCAM).Or.EqualTo(SAFE),
                    $"Email {i} should have status SCAM or SAFE");
            }
        }
    }
}