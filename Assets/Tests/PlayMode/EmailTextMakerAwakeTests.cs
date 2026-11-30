using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using static PhisGo.Tests.PlayMode.EmailTestSupport;

namespace PhisGo.Tests.PlayMode
{
    // Tests for EmailTextMaker.Awake(), which builds the table of all email texts.
    // In PlayMode, Unity calls Awake() as soon as the component is added.
    public class EmailTextMakerAwakeTests
    {
        private GameObject makerObject;

        // The table built by Awake(), indexed as [inbox entry, status]
        private string[,] emailTexts;

        // Runs before each test: creates the component, then gets its table
        [SetUp]
        public void SetUp()
        {
            makerObject = new GameObject("EmailTextMaker");
            EmailTextMaker maker = makerObject.AddComponent<EmailTextMaker>();

            // The table is private, so the test uses reflection to read it
            FieldInfo tableField = typeof(EmailTextMaker).GetField(
                "possibleEmailTexts", BindingFlags.NonPublic | BindingFlags.Instance);
            emailTexts = (string[,])tableField.GetValue(maker);
        }

        // Runs after each test so no objects are left behind
        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(makerObject);
        }

        // The table needs one row per inbox entry and two columns: scam and safe
        [Test]
        public void Awake_CreatesOneScamAndOneSafeSlotPerInboxEntry()
        {
            Assert.AreEqual(GameData.NUM_EMAILS, emailTexts.GetLength(0),
                "The table should have one row for each inbox entry");
            Assert.AreEqual(2, emailTexts.GetLength(1),
                "Each row should have a scam column and a safe column");
        }

        // Runs 10 times (5 entries x 2 statuses). Each slot must have the correct
        // sender and subject, followed by a message.
        [Test]
        public void Awake_FillsSlotWithExpectedHeaderAndABody(
            [Values(0, 1, 2, 3, 4)] int inboxIndex,
            [Values(SCAM, SAFE)] int status)
        {
            string expectedHeader = ExpectedHeader(inboxIndex, status);
            string emailText = emailTexts[inboxIndex, status];

            StringAssert.StartsWith(expectedHeader, emailText,
                $"Wrong sender or subject for entry {inboxIndex}, status {status}");
            // Being longer than the header means there is a message after it
            Assert.Greater(emailText.Length, expectedHeader.Length,
                $"Email for entry {inboxIndex}, status {status} has no message");
        }
    }
}
