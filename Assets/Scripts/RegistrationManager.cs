using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
// manages the registration process, including user input handling, feedback display, and scene transition after successful registration.
public class RegistrationManager : MonoBehaviour

{
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_InputField confirmPasswordInput;
    public TMP_Text feedbackMessage;
    public GameObject continueButton;
    // Initializes the registration UI by clearing feedback messages and hiding the continue button.
    private void Start()
    {
        feedbackMessage.text = "";
        continueButton.SetActive(false);
    }
    // Collects user input from the registration form, validates it, and attempts to register a new account. Provides feedback to the user based on the registration outcome.
    public void RegisterUser()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;
        string confirmPassword = confirmPasswordInput.text;

        if (AccountManager.Register(username, password, confirmPassword, out string message))
        {
            feedbackMessage.text = message;
            feedbackMessage.color = Color.green;

            usernameInput.text = "";
            passwordInput.text = "";
            confirmPasswordInput.text = "";

            continueButton.SetActive(true);
        }
        else
        {
            feedbackMessage.text = message;
            feedbackMessage.color = Color.red;

            continueButton.SetActive(false);
        }

    }
    //Authenticates an existing user and displays login feedback. 
    public void LoginUser()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        if (AccountManager.Login(username, password, out string message))
        {
            feedbackMessage.text = message;
            feedbackMessage.color = Color.green;

            usernameInput.text = "";
            passwordInput.text = "";
            confirmPasswordInput.text = "";

            continueButton.SetActive(true);
        }
        else
        {
            feedbackMessage.text = message;
            feedbackMessage.color = Color.red;

            continueButton.SetActive(false);
        }
    }
    
    // Loads the main game scene when the user clicks the continue button after successful registration.
    public void ContinueToGame()
    {
        SceneManager.LoadScene("MainScene");
    }
}