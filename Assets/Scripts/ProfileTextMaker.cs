using UnityEngine;
using TMPro; 

/*
This class sets and updates the text boxes in the profile window
*/
public class ProfileTextMaker : MonoBehaviour
{
    // Text objects for the window. 
    // The initial values are set in the Inspector window
    [SerializeField] private TextMeshProUGUI scoreText; 
    [SerializeField] private TextMeshProUGUI numCorrectText; 
    [SerializeField] private TextMeshProUGUI numIncorrectText; 

    /*
    This method updates the text for user feedback messages. OnEnable runs automatically
    when the window opens
    */
    private void OnEnable()
    {
        if (scoreText != null) // assures text object was assigned in inspector
        {
            scoreText.text = "Score: " + ScoreManager.Instance.GetScore();
        }
        if (numCorrectText != null) // assures text object was assigned in inspector
        {
            numCorrectText.text = "Emails reported correctly: " + ProgressTracker.GetCorrect();
        }
        if (numIncorrectText != null) // assures text object was assigned in inspector
        {
            numIncorrectText.text = "Emails reported incorrectly: " + ProgressTracker.GetIncorrect();
        }
    }
}
