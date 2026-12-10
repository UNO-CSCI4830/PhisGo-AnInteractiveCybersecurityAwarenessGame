using System;
using System.Security.Cryptography;
using UnityEngine;

// Handles user registration, input validation, and passowrd hashing and also the local account storage.
public static class AccountManager
{
    // Minimum required Lengths for username and password.
    private const int MinUsernameLength = 3;
    private const int MinPasswordLength = 6;

    // Checks if the username is valid and meets the minimum length requirement.
    private static bool IsValidUsername(string username)
    {
        return !string.IsNullOrWhiteSpace(username) && username.Length >= MinUsernameLength;
    }
    // checks if the password is valid and meets the minimum length requirement.
    public static bool IsValidPassword(string password)
    {
        return !string.IsNullOrWhiteSpace(password) && password.Length >= MinPasswordLength;
    }
    // Checks if the password and confirm password match.
    public static bool PasswordsMatch(string password, string confirmPassword)
    {
        return password == confirmPassword;
    }
    // checks if an account with the given username already exists in PlayerPrefs.
    public static bool AccountExists(string username)
    {
        return PlayerPrefs.HasKey(GetAccountKey(username));
    }
    // generates a unique key for storing the account information in PlayerPrefs based on the username.
    private static string GetAccountKey(string username)
    {
        return $"Account_{username.Trim().ToLowerInvariant()}";
    }
    // Hashes the password using PBKDF2 with SHA256 and a salt, returning the hashed password as a base64 string.
    private static string PasswordHash(string password, byte[] salt)
    {
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 600000, HashAlgorithmName.SHA256))
        {
            return Convert.ToBase64String(pbkdf2.GetBytes(32));
        }
    }
    // Validates user input and registers a new account if all the registratoin requirements are satisfied.
    public static bool Register(
        string username,
        string password,
        string confirmPassword,
        out string message
    )

    {
        if (!IsValidUsername(username))
        {
            message = "Username must be at least " + MinUsernameLength + " characters long.";
            return false;
        }

        if (!IsValidPassword(password))
        {
            message = "Password must be at least " + MinPasswordLength + " characters long.";
            return false;
        }

        if (!PasswordsMatch(password, confirmPassword))
        {
            message = "Passwords do not match.";
            return false;
        }

        if (AccountExists(username))
        {
            message = "Account already exists.";
            return false;
        }
        //Generates a random salt for the password hashing process.
        byte[] salt = new byte[16];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        string hashedPassword = PasswordHash(password, salt);

        UserAccount newUser = new UserAccount(username, hashedPassword, Convert.ToBase64String(salt));
        //Serializes the new user account to JSON and stores it in PlayerPrefs.
        string userJson = JsonUtility.ToJson(newUser);

        PlayerPrefs.SetString(GetAccountKey(username), userJson);
        PlayerPrefs.Save();

        message = "Registration successful!";
        return true;
    }

    //Verifies the credentials of an existing user account. 
    public static bool Login(
        string username,
        string password,
        out string message
    )
    {
        return Login(username, password, out message, out _);
    }

    //Verifies the credentials of an existing user account and retrieves the user account information if the login is successful.
    public static bool Login(
        string username,
        string password,
        out string message,
        out UserAccount userAccount
    )
    {
        userAccount = null;
        
        //Checks for empty input.
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            message = "Username and password cannot be empty.";
            return false;
        }

        //Checks if the account exists in PlayerPrefs.
        if (!AccountExists(username))
        {
            message = "Account does not exist.";
            return false;
        }

        //retrieves the stored user account information from PlayerPrefs and deserializes it from JSON.
        string userJson = PlayerPrefs.GetString(GetAccountKey(username));
        try {
            UserAccount existingUser = JsonUtility.FromJson<UserAccount>(userJson);
            if (existingUser == null || string.IsNullOrEmpty(existingUser.salt) || string.IsNullOrEmpty(existingUser.passwordHash))
            {
                message = "Corrupted user data.";
                return false;
            }
            
            // Hashes the entered password using the original salt. 
            byte[] salt = Convert.FromBase64String(existingUser.salt);
            string hashedPassword = PasswordHash(password, salt);

            //Verifies the entered password. 
            if (hashedPassword != existingUser.passwordHash)
            {
                message = "Incorrect password.";
                return false;
            }
            userAccount = existingUser;
            message = "Login successful!";
            return true;
        }
        catch (Exception)
        {
            message = "Error reading user data.";
            return false;
        }
       
    }
    
}