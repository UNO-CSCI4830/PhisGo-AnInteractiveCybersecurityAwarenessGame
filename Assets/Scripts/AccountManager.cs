using System;
using System.Security.Cryptography;
using UnityEngine;

public static class AccountManager
{
    private static bool IsValidUsername(string username)
    {
        return !string.IsNullOrWhiteSpace(username) && username.Length >= 3;
    }

    public static bool IsValidPassword(string password)
    {
        return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
    }

    public static bool PasswordsMatch(string password, string confirmPassword)
    {
        return password == confirmPassword;
    }

    public static bool AccountExists(string username)
    {
        return PlayerPrefs.HasKey(GetAccountKey(username));
    }

    private static string GetAccountKey(string username)
    {
        return $"Account_{username.Trim().ToLowerInvariant()}";
    }

    private static string PasswordHash(string password, byte[] salt)
    {
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 600000, HashAlgorithmName.SHA256))
        {
            return Convert.ToBase64String(pbkdf2.GetBytes(32));
        }
    }

    public static bool Register(
        string username,
        string password,
        string confirmPassword,
        out string message
    )

    {
        if (!IsValidUsername(username))
        {
            message = "Username must be at least 3 characters long.";
            return false;
        }

        if (!IsValidPassword(password))
        {
            message = "Password must be at least 6 characters long.";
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

        byte[] salt = new byte[16];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        string hashedPassword = PasswordHash(password, salt);

        UserAccount newUser = new UserAccount(username, hashedPassword, Convert.ToBase64String(salt));

        string userJson = JsonUtility.ToJson(newUser);

        PlayerPrefs.SetString(GetAccountKey(username), userJson);
        PlayerPrefs.Save();

        message = "Registration successful!";
        return true;
    }
}