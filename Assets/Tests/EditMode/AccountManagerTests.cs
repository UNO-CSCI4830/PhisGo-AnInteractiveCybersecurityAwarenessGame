using NUnit.Framework;
using UnityEngine;
using System;

public class AccountManagerTests
{
    [Test]
    public void IsValidPassword_ValidPassword_ReturnsTrue()
    {
        Assert.IsTrue(AccountManager.IsValidPassword("validPassword"));
    }

    [Test]
    public void IsValidPassword_InvalidPassword_ReturnsFalse()
    {
        bool result = AccountManager.IsValidPassword("123");

        Assert.AreEqual(false, result, "Debug: Expected false for password '123', but got true.");
    }

    [Test]
    public void IsValidPassword_EmptyPassword_ReturnsFalse()
    {
        string password = "";
        bool result = AccountManager.IsValidPassword(password);
        
        UnityEngine.Debug.Log($"Testing IsValidPassword with password: '{password}'");

        Assert.IsFalse(result);
    }

    [Test]
    public void PasswordsMatch_MatchingPasswords_ReturnsTrue()
    {
        Assert.IsTrue(AccountManager.PasswordsMatch("hello123", "hello123"));

    }

    [Test]
    public void PasswordsMatch_DifferentPasswrords_ReturnsFalse()
    {
        Assert.IsFalse(AccountManager.PasswordsMatch("hello123", "world456"));
    }

    [Test]
    public void PasswordsMatch_CaseSensitiveMismatch_ReturnsFalse()
    {
        Assert.IsFalse(AccountManager.PasswordsMatch("hello123", "Hello123"));
    }

    [Test]
    public void AccountExists_ExistingAccount_ReturnsTrue()
    {
        string username = "test_existing_user_123";
        string key = "Account_" + username.ToLowerInvariant();

        try{
            PlayerPrefs.SetString(key, "test_account_data");
            Assert.IsTrue(AccountManager.AccountExists(username));
    
        }

        finally{
            PlayerPrefs.DeleteKey(key);
        }
    }

    [Test]
    public void AccountExists_NonExistingAccount_ReturnsFalse()
    {
        string username = "test_non_existing_user_123";
        string key = "Account_" + username.ToLowerInvariant();
        
        try
        {
            PlayerPrefs.DeleteKey(key);
            Assert.IsFalse(AccountManager.AccountExists(username));
        }
        finally
        {
            PlayerPrefs.DeleteKey(key);
        }
    }

    [Test]
    public void AccountExists_CaseInsensitive_ReturnTrue()
    {
        string username = "test_case_insensitive_user_123";
        string key = "Account_" + username.ToLowerInvariant();

        try
        {
            PlayerPrefs.SetString(key, "test_account_data");
            Assert.IsTrue(AccountManager.AccountExists(username.ToUpperInvariant()));
        }
        finally
        {
            PlayerPrefs.DeleteKey(key);
        }
    }

    [Test]
    public void Register_ValidInformation_ReturnsTrue()
    {
        string username = "test_" + Guid.NewGuid().ToString("N");
        string key = "Account_" + username.ToLowerInvariant();
        try{
            string message;
            bool result = AccountManager.Register(
                username,
                "password123",
                "password123",
                out message
            );
            Assert.IsTrue(result);
            Assert.AreEqual("Registration successful!", message);
            Assert.IsTrue(AccountManager.AccountExists(username));
        }
        finally
        {
            PlayerPrefs.DeleteKey(key);
        }
    }

    [Test]
    public void Register_ShortUsername_ReturnsFalse()
    {
        string message;
        bool result = AccountManager.Register(
            "ab",
            "password123",
            "password123",
            out message
        );
        Assert.IsFalse(result);
        Assert.AreEqual("Username must be at least 3 characters long.", message);
    }

    [Test]
    public void Register_ShortPassword_ReturnsFalse()
    {
        string message;
        bool result = AccountManager.Register(
            "validUsername",
            "123",
            "123",
            out message
        );
        Assert.IsFalse(result);
        Assert.AreEqual("Password must be at least 6 characters long.", message);
    }

    [Test]
    public void Register_PasswordsDoNotMatch_ReturnsFalse()
    {
        string message;
        bool result = AccountManager.Register(
            "validUsername",
            "password123",
            "differentPassword",
            out message
        );
        Assert.IsFalse(result);
        Assert.AreEqual("Passwords do not match.", message);
    }

    [Test]
    public void Register_ExistingAccount_ReturnsFalse()
    {
        string username = "test_existing_account_" + Guid.NewGuid().ToString("N");
        string key = "Account_" + username.ToLowerInvariant();
        try
        {
            PlayerPrefs.SetString(key, "test_account_data");
            string message;
            bool result = AccountManager.Register(
                username,
                "password123",
                "password123",
                out message
            );
            Assert.IsFalse(result);
            Assert.AreEqual("Account already exists.", message);
        }
        finally
        {
            PlayerPrefs.DeleteKey(key);
        }
    }
}