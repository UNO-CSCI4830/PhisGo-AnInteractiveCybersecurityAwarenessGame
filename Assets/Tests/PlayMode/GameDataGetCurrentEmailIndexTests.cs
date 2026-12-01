using NUnit.Framework;
using static PhisGo.Tests.PlayMode.EmailTestSupport;

namespace PhisGo.Tests.PlayMode
{
    // Tests GameData.getCurrentEmailIndex()
    public class GameDataGetCurrentEmailIndexTests
    {
        private const int NO_EMAIL_SELECTED = -1;
        private GameDataSnapshot originalGameData;

        // Save GameData and clear selection before each test
        [SetUp]
        public void SetUp()
        {
            originalGameData = new GameDataSnapshot();
            GameData.ResetCurrentEmailForTests();
        }

        // Restore GameData after each test
        [TearDown]
        public void TearDown()
        {
            originalGameData.Restore();
        }

        // Returns -1 when no email is selected
        [Test]
        public void GetCurrentEmailIndex_Initially_ReturnsMinusOne()
        {
            Assert.AreEqual(NO_EMAIL_SELECTED, GameData.getCurrentEmailIndex(),
                "Expected -1 when no email is selected");
        }

        // Returns the stored index after a valid update
        [Test]
        public void GetCurrentEmailIndex_AfterValidUpdate_ReturnsStoredIndex(
            [Values(0, 1, 2, 3, 4)] int index)
        {
            GameData.updateCurrentEmailIndex(index);

            Assert.AreEqual(index, GameData.getCurrentEmailIndex(),
                $"Expected selected index {index}");
        }

        // Keeps the previous index when an out-of-range index is passed
        [Test]
        public void GetCurrentEmailIndex_AfterInvalidUpdate_KeepsPreviousIndex(
            [Values(int.MinValue, -1, 5, int.MaxValue)] int badIndex)
        {
            GameData.updateCurrentEmailIndex(2);
            GameData.updateCurrentEmailIndex(badIndex);

            Assert.AreEqual(2, GameData.getCurrentEmailIndex(),
                $"Invalid index {badIndex} should not change the current index");
        }
    }
}