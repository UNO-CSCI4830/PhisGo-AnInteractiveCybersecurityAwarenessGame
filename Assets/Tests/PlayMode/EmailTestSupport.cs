namespace PhisGo.Tests.PlayMode
{
    // Test data and helper methods shared by the test classes in this folder
    internal static class EmailTestSupport
    {
        // The two statuses an email can have in GameData
        public const int SCAM = 0;
        public const int SAFE = 1;

        // The sender and subject each email should have.
        // Rows are inbox entries 0-4. Columns are { SCAM, SAFE }.
        //
        // These are typed out here on purpose. If the tests read them from the game code, a wrong email in the game would still pass.
        // Typos in the scam emails are intentional: they are clues for the player.
        private static readonly string[,] ExpectedHeaders =
        {
            // Entry 0: book order
            {
                "sender: BuyAndSelBokks@gmail.com\nsubject: Order Confirmation Needed\n\n",
                "sender: BuyAndSellBooks@bsb.org\nsubject: Order Confirmation\n\n"
            },
            // Entry 1: LinkedIn invitation
            {
                "sender: Linkedin@phishmail.com\nsubject: I Want to Connect\n\n",
                "sender: invitations@linkedin.com\nsubject: Maria Lopez wants to connect with you\n\n"
            },
            // Entry 2: bank
            {
                "sender: security@firstnatl-bank-alerts.net\nsubject: URGENT!!! Your account is SUSPENDED\n\n",
                "sender: statements@firstnationalbank.com\nsubject: Your October statement is ready\n\n"
            },
            // Entry 3: package delivery
            {
                "sender: shipfast-delivery@gmail.com\nsubject: Package could not be delivered - pay fee now\n\n",
                "sender: tracking@shipfast.com\nsubject: Your package has shipped\n\n"
            },
            // Entry 4: prize (scam) or library notice (safe)
            {
                "sender: WINNER@free-prizes-now.xyz\nsubject: CONGRATULATIONS!!! You Have Won $1,000,000\n\n",
                "sender: notices@citylibrary.org\nsubject: Library book due soon\n\n"
            }
        };

        // Returns the sender and subject lines that an email should start with
        public static string ExpectedHeader(int inboxIndex, int status)
        {
            return ExpectedHeaders[inboxIndex, status];
        }

        // Gives every inbox email the same status.
        // The game picks statuses at random, so tests set them to get repeatable results.
        public static void SetAllStatuses(int status)
        {
            var statuses = new int[GameData.NUM_EMAILS];
            for (int i = 0; i < statuses.Length; i++)
            {
                statuses[i] = status;
            }
            GameData.SetStatusesForTests(statuses);
        }
    }

    // Remembers the values in GameData so a test can put them back afterwards.
    // Create one in [SetUp] before changing anything, then call Restore() in [TearDown].
    internal class GameDataSnapshot
    {
        private readonly int[] savedStatuses = new int[GameData.NUM_EMAILS];
        private readonly int savedCurrentIndex;

        public GameDataSnapshot()
        {
            for (int i = 0; i < savedStatuses.Length; i++)
            {
                savedStatuses[i] = GameData.getEmailStatus(i);
            }
            savedCurrentIndex = GameData.getCurrentEmailIndex();
        }

        public void Restore()
        {
            GameData.SetStatusesForTests(savedStatuses);

            // Reset to "no email selected" first, because updateCurrentEmailIndex ignores -1. If an email was selected before, this selects it again.
            GameData.ResetCurrentEmailForTests();
            GameData.updateCurrentEmailIndex(savedCurrentIndex);
        }
    }
}
