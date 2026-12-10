using NUnit.Framework;
using static PhisGo.Tests.PlayMode.EmailTestSupport;

namespace PhisGo.Tests.PlayMode
{
    // Tests for GameData.getEmailStatus(index), which returns whether the email at that inbox index is a scam or safe
    public class GameDataGetEmailStatusTests
    {
        // The value getEmailStatus returns for an index that does not exist
        // (the error value)
        private const int INVALID_INDEX_RESULT = -1;

        // GameData's values from before the test
        private GameDataSnapshot originalGameData;

        // Runs before each test and saves GameData
        [SetUp]
        public void SetUp()
        {
            originalGameData = new GameDataSnapshot();
        }

        // Runs after each test and restores GameData
        [TearDown]
        public void TearDown()
        {
            originalGameData.Restore();
        }

        // Runs 10 times (5 entries x 2 statuses).
        // All the other emails get the opposite status, so the test fails if the index is correct but the method reads the wrong one.
        [Test]
        public void GetEmailStatus_ValidIndex_ReturnsThatEntrysStatus(
            [Values(0, 1, 2, 3, 4)] int index,
            [Values(SCAM, SAFE)] int expectedStatus)
        {
            int otherStatus = expectedStatus == SCAM ? SAFE : SCAM;
            var statuses = new int[GameData.NUM_EMAILS];
            for (int i = 0; i < statuses.Length; i++)
            {
                statuses[i] = i == index ? expectedStatus : otherStatus;
            }
            GameData.SetStatusesForTests(statuses);

            int actualStatus = GameData.getEmailStatus(index);

            Assert.AreEqual(expectedStatus, actualStatus,
                $"Wrong status returned for entry {index}");
        }

        // Tests just outside the valid range (-1 and 5) and the smallest and largest possible integers
        [Test]
        public void GetEmailStatus_IndexOutOfRange_ReturnsMinusOne(
            [Values(int.MinValue, -1, 5, int.MaxValue)] int badIndex)
        {
            int result = GameData.getEmailStatus(badIndex);

            Assert.AreEqual(INVALID_INDEX_RESULT, result,
                $"Index {badIndex} should return the error value");
        }
    }
}
