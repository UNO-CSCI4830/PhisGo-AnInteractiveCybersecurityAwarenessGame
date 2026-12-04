using UnityEngine;
using TMPro;

/*
This class stores the text for all the inbox previews that the game displays and returns 
the correct one to display when an inbox entry is generated
*/
public class InboxPreviewMaker : MonoBehaviour
{
    // Text object to display the inbox email. The value is set in the Inspector window
    [SerializeField] private TMP_Text myInboxText;
    // Index of email preview in the inbox. The value is set in the Inspector window
    [SerializeField] private int previewNumber;

    /*
    This 2D array stores all possible inbox previews for the game 
    first index - number of entries in the inbox
    second index - number of possible email previews to display for that entry
    */
    private string[,] possibleInboxTexts;

    /*
    The Awake method runs automatically once at the beginning when the game is played. 
    It initializes all locations in the possibleInboxTexts field. 
    It stores each preview text possibility as a single string.
    */
    private void Awake() 
    {
        possibleInboxTexts = new string[GameData.NUM_EMAILS, 2];

        /* FIRST INBOX ENTRY **********************************************/
        // index 0 is the scam email preview 
        possibleInboxTexts[0, 0] = "sender: BuyAndSelBokks@gmail.com\nsubject: Order Confirmation Needed\n\n"; 
        // index 1 is the safe email preview
        possibleInboxTexts[0, 1] = "sender: BuyAndSellBooks@bsb.org\nsubject: Order Confirmation\n\n";

        /* SECOND INBOX ENTRY **********************************************/
        // index 0 is the scam email preview 
        possibleInboxTexts[1, 0] = "sender: Linkedin@phishmail.com\nsubject: I Want to Connect\n\n"; 
        // index 1 is the safe email preview
        possibleInboxTexts[1, 1] = "sender: invitations@linkedin.com\nsubject: Maria Lopez wants to connect with you\n\n";

        /* THIRD INBOX ENTRY **********************************************/
        // index 0 is the scam email preview 
        possibleInboxTexts[2, 0] = "sender: security@firstnatl-bank-alerts.net\nsubject: URGENT!!! Your account is SUSPENDED\n\n"; 
        // index 1 is the safe email preview
        possibleInboxTexts[2, 1] = "sender: statements@firstnationalbank.com\nsubject: Your October statement is ready\n\n";

        /* FOURTH INBOX ENTRY **********************************************/
        // index 0 is the scam email preview 
        possibleInboxTexts[3, 0] = "sender: shipfast-delivery@gmail.com\nsubject: Package could not be delivered - pay fee now\n\n"; 
        // index 1 is the safe email preview
        possibleInboxTexts[3, 1] = "sender: tracking@shipfast.com\nsubject: Your package has shipped\n\n";

        /* FIFTH INBOX ENTRY **********************************************/
        // index 0 is the scam email preview 
        possibleInboxTexts[4, 0] = "sender: WINNER@free-prizes-now.xyz\nsubject: CONGRATULATIONS!!! You Have Won $1,000,000\n\n"; 
        // index 1 is the safe email preview
        possibleInboxTexts[4, 1] = "sender: notices@citylibrary.org\nsubject: Library book due soon\n\n";
    }

    /*
    This method assigns one of the possible email preview texts for the given inbox 
    location (stored in previewNumber) to the inboxText object. 
    The choice of assigning a safe or scam email is based on the corresponding entry in the 
    emailStatus array from the GameData class.
    */
    void Update()
    {
        // assures myInboxText object was assigned in inspector and previewNumber from
        // inspector is not out of bounds
        if (myInboxText != null && previewNumber >= 0 && previewNumber < GameData.NUM_EMAILS) 
        {
            int choiceForEntry = GameData.getEmailStatus(previewNumber); // 0 or 1 from GameData
            myInboxText.text = possibleInboxTexts[previewNumber, choiceForEntry];
        }              
    }
}
