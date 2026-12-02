using UnityEngine;
using TMPro; 

/*
This class stores the current level the game is on and has methods to display the level
and add a feedback window after the level is complete
Methods to update the level will be added later.
*/
public class LevelManager : MonoBehaviour
{
    // This public static instance of this class makes a Singleton that can be invoked later
    public static LevelManager Instance { get; private set; }

    // Text object to display the level. The initial value is set in the Inspector window
    [SerializeField] private TextMeshProUGUI levelText; 

    // Window to display when a level is completed
    // The initial value is set in the Inspector window
    [SerializeField] private GameObject endWindow;

    // Text objects for the feedback window. 
    // The initial values are set in the Inspector window
    [SerializeField] private TextMeshProUGUI scoreText; 
    [SerializeField] private TextMeshProUGUI numCorrectText; 
    [SerializeField] private TextMeshProUGUI numIncorrectText; 

    
    private int level = 1;  // begin the game at level 1

    /*
    The Awake method runs automatically once at the beginning when the game is played.
    It sets up a single instance of this class.
    */
    void Awake()
    {
        // Establish the Singleton instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);  // prevent duplicates
        }       
    }

    /*
    The Start method runs automatically once at the beginning after the awake method finishes.
    It displays the initial score text on the screen
    */
    void Start()
    {
        UpdateLevelDisplay();
    }

    /*
    This method is the getter for level
    */
    public int getLevel()
    {
        return level;
    }

    /*
    This method increases the player's level by 1
    */
    public void LevelUp()
    {
        level++;
    }

    /*
    This method assigns the text with the current level to the levelText object. 
    */
    private void UpdateLevelDisplay()
    {
        if (levelText != null) // assures levelText object was assigned in inspector
        {
            levelText.text = "Level: " + level;
        }
    }  

    /*
    This method displays a feedback window after checking if the level is completed
    */  
    public void EndLevel()
    {
        // assures window object was assigned in inspector and then checks if
        // level is complete
        if (endWindow != null && ProgressTracker.LevelComplete()) 
        {
            UpdateText();
            endWindow.SetActive(true); 
        }
    }

    /*
    This method updates the text for user feedback messages
    */
    private void UpdateText()
    {
        if (scoreText != null) // assures text object was assigned in inspector
        {
            scoreText.text = "Score: " + ScoreManager.Instance.GetScore();
        }
        if (numCorrectText != null) // assures text object was assigned in inspector
        {
            numCorrectText.text = "Correct: " + ProgressTracker.GetCorrect();
        }
        if (numIncorrectText != null) // assures text object was assigned in inspector
        {
            numIncorrectText.text = "Incorrect: " + ProgressTracker.GetIncorrect();
        }
    }
}
