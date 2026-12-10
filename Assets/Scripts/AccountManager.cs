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
}