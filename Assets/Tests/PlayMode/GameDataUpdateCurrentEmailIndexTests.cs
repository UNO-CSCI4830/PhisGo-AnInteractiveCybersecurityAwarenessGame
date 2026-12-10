using NUnit.Framework;

namespace PhisGo.Tests.PlayMode
{
    // Tests for GameData.updateCurrentEmailIndex(newIndex), which records the email the player is viewing. getCurrentEmailIndex() is used to check the result.
    public class GameDataUpdateCurrentEmailIndexTests
    {
        // The current email index when the player has not picked an email
        private const int NO_EMAIL_SELECTED = -1;

        // GameData's values from before the test
        private GameDataSnapshot originalGameData;

        // GameData keeps its values between tests. Before each test, Its values are saved and then reset to no email selected.
        [SetUp]
        public void SetUp()
        {
            originalGameData = new GameDataSnapshot();
            GameData.ResetCurrentEmailForTests();
        }

        // Runs after each test and restores GameData
        [TearDown]
        public void TearDown()
        {
            originalGameData.Restore();
        }

        // Runs once for each valid index. A valid index should be stored.
        [Test]
        public void UpdateCurrentEmailIndex_ValidIndex_StoresIt(
            [Values(0, 1, 2, 3, 4)] int index)
        {
            GameData.updateCurrentEmailIndex(index);

            Assert.AreEqual(index, GameData.getCurrentEmailIndex(),
                "A valid index should be stored");
        }

        // An invalid index must not replace an email that is already selected. Index 3 is selected, so an invalid index should not replace it.
        [Test]
        public void UpdateCurrentEmailIndex_IndexOutOfRange_KeepsPreviousIndex(
            [Values(int.MinValue, -1, 5, int.MaxValue)] int badIndex)
        {
            GameData.updateCurrentEmailIndex(3);

            GameData.updateCurrentEmailIndex(badIndex);

            Assert.AreEqual(3, GameData.getCurrentEmailIndex(),
                $"Index {badIndex} should not replace the selected email");
        }

        // An invalid index must not select an email. NUM_EMAILS (5) is the first index that is too large.
        [Test]
        public void UpdateCurrentEmailIndex_OutOfRangeWithNothingSelected_StaysUnselected()
        {
            GameData.updateCurrentEmailIndex(GameData.NUM_EMAILS);

            Assert.AreEqual(NO_EMAIL_SELECTED, GameData.getCurrentEmailIndex(),
                "An invalid index should not select an email");
        }

        // A new valid index replaces the old one. Index 4 is selected, so index 0 should replace it.
        [Test]
        public void UpdateCurrentEmailIndex_SecondValidIndex_ReplacesTheFirst()
        {
            GameData.updateCurrentEmailIndex(4);

            GameData.updateCurrentEmailIndex(0);

            Assert.AreEqual(0, GameData.getCurrentEmailIndex(),
                "The new index should replace the old one");
        }
    }
}
