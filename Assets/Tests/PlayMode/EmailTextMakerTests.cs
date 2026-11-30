using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using static PhisGo.Tests.PlayMode.EmailTestSupport;

namespace PhisGo.Tests.PlayMode
{
    /*
    Tests for EmailTextMaker.OnButtonClick(), which runs when the player clicks an
    inbox entry. It should:
      1. Show that entry's email (scam or safe version) in the text box.
      2. Tell GameData that this entry is now the current email.

    These are PlayMode tests because the email texts are built in Awake(), which
    Unity calls automatically in PlayMode when the component is added.
    */
    public class EmailTextMakerTests
    {
        // Starting text of the text box. If it is still there after a click,
        // the click did not change the text.
        private const string UNCHANGED_TEXT = "unchanged";

        // inboxIndex is private (the game sets it in the Unity Inspector),
        // so the tests use reflection to set it
        private static readonly FieldInfo InboxIndexField =
            typeof(EmailTextMaker).GetField("inboxIndex", BindingFlags.NonPublic | BindingFlags.Instance);

        // GameObjects made during a test, kept so they can be deleted afterwards
        private readonly List<GameObject> createdObjects = new List<GameObject>();

        // GameData's values from before the test
        private GameDataSnapshot originalGameData;

        // ---- Setup and cleanup -----------------------------------------------

        // Runs before each test. Saves GameData, then gives every test the same
        // starting state: no email selected, and every email is a scam.
        [SetUp]
        public void SetUp()
        {
            originalGameData = new GameDataSnapshot();
            GameData.ResetCurrentEmailForTests();
            SetAllStatuses(SCAM);
        }

        // Runs after each test. Deletes the objects it made and restores GameData.
        [TearDown]
        public void TearDown()
        {
            foreach (GameObject createdObject in createdObjects)
            {
                Object.DestroyImmediate(createdObject);
            }
            createdObjects.Clear();
            originalGameData.Restore();
        }

        // ---- Helpers ---------------------------------------------------------

        // Creates an EmailTextMaker for one inbox entry.
        // Use hasTextBox: false to act as if no text box was set in the Inspector.
        private EmailTextMaker CreateMaker(int inboxIndex, bool hasTextBox = true)
        {
            var makerObject = new GameObject("EmailTextMaker_" + inboxIndex);
            createdObjects.Add(makerObject);
            EmailTextMaker maker = makerObject.AddComponent<EmailTextMaker>();
            InboxIndexField.SetValue(maker, inboxIndex);

            if (hasTextBox)
            {
                var textObject = new GameObject("EmailText");
                createdObjects.Add(textObject);
                maker.emailText = textObject.AddComponent<TextMeshProUGUI>();
                maker.emailText.text = UNCHANGED_TEXT;
            }

            return maker;
        }

        // ---- A. The correct email is shown -----------------------------------

        // Runs 10 times (5 entries x 2 statuses). A click must show the email
        // that matches both the entry and its status.
        [Test]
        public void OnButtonClick_ShowsTheEmailMatchingEntryAndStatus(
            [Values(0, 1, 2, 3, 4)] int inboxIndex,
            [Values(SCAM, SAFE)] int status)
        {
            SetAllStatuses(status);
            EmailTextMaker maker = CreateMaker(inboxIndex);

            maker.OnButtonClick();

            StringAssert.StartsWith(ExpectedHeader(inboxIndex, status), maker.emailText.text,
                $"Wrong email shown for entry {inboxIndex}, status {status}");
        }

        // Only entry 1 is safe. Clicking it must use its own status,
        // not the status of another entry.
        [Test]
        public void OnButtonClick_MixedStatuses_UsesTheClickedEntrysStatus()
        {
            GameData.SetStatusesForTests(new[] { SCAM, SAFE, SCAM, SCAM, SCAM });
            EmailTextMaker maker = CreateMaker(1);

            maker.OnButtonClick();

            StringAssert.StartsWith(ExpectedHeader(1, SAFE), maker.emailText.text,
                "Clicking entry 1 should show its safe email");
        }

        // ---- B. The current email is recorded --------------------------------

        // Runs once for each entry. The clicked entry becomes the current email.
        [Test]
        public void OnButtonClick_SetsCurrentEmailToClickedEntry(
            [Values(0, 1, 2, 3, 4)] int inboxIndex)
        {
            EmailTextMaker maker = CreateMaker(inboxIndex);

            maker.OnButtonClick();

            Assert.AreEqual(inboxIndex, GameData.getCurrentEmailIndex(),
                "The clicked entry should be the current email");
        }

        // After two clicks, the latest one counts
        [Test]
        public void OnButtonClick_ClickingEntryTwoThenFour_LeavesCurrentEmailAtFour()
        {
            EmailTextMaker entryTwo = CreateMaker(2);
            EmailTextMaker entryFour = CreateMaker(4);

            entryTwo.OnButtonClick();
            entryFour.OnButtonClick();

            Assert.AreEqual(4, GameData.getCurrentEmailIndex(),
                "The latest click should set the current email");
        }

        // ---- C. Bad setup is handled safely ----------------------------------

        // Without a text box, nothing can be shown, but the click must not crash
        [Test]
        public void OnButtonClick_NoTextBoxAssigned_DoesNotThrow()
        {
            EmailTextMaker maker = CreateMaker(3, hasTextBox: false);

            Assert.DoesNotThrow(() => maker.OnButtonClick(),
                "A missing text box should not cause an error");
        }

        // Without a text box, the current email must still be recorded
        [Test]
        public void OnButtonClick_NoTextBoxAssigned_StillSetsCurrentEmail()
        {
            EmailTextMaker maker = CreateMaker(3, hasTextBox: false);

            maker.OnButtonClick();

            Assert.AreEqual(3, GameData.getCurrentEmailIndex(),
                "The current email should be set even without a text box");
        }

        // -1 and 5 are just outside the valid range of 0-4. The click must not
        // crash, change the text or change the current email.
        [Test]
        public void OnButtonClick_InboxIndexOutOfRange_ChangesNothing(
            [Values(-1, 5)] int badIndex)
        {
            // Select a valid email first, to check that it stays selected
            CreateMaker(3).OnButtonClick();
            EmailTextMaker badMaker = CreateMaker(badIndex);

            Assert.DoesNotThrow(() => badMaker.OnButtonClick(),
                $"Index {badIndex} should not cause an error");

            Assert.AreEqual(UNCHANGED_TEXT, badMaker.emailText.text,
                $"Index {badIndex} should not change the text");
            Assert.AreEqual(3, GameData.getCurrentEmailIndex(),
                $"Index {badIndex} should not change the current email");
        }

        // ---- D. Repeat clicks ------------------------------------------------

        // An email must not change when the player opens it again
        [Test]
        public void OnButtonClick_SameEntryClickedTwice_ShowsSameTextBothTimes()
        {
            EmailTextMaker maker = CreateMaker(1);

            maker.OnButtonClick();
            string firstText = maker.emailText.text;
            maker.OnButtonClick();
            string secondText = maker.emailText.text;

            Assert.AreEqual(firstText, secondText,
                "The email should not change on a second click");
        }
    }
}
