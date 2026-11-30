using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class RegistrationManager : MonoBehaviour 

{
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_InputField confirmPasswordInput;
    public TMP_Text feedbackMessage;
    public GameObject continueButton;

    private void Start()
    {
        feedbackMessage.text = "";
        continueButton.SetActive(false);
    }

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
    public void ContinueToGame()
    {
        SceneManager.LoadScene("MaineScene");
    }
}