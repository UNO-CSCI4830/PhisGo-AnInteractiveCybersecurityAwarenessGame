using System;

[Serializable]
public class UserAccount
{
    public string username;
    public string passwordHash;
    public string salt;

    public UserAccount(string username, string passwordHash, string salt)
    {
        this.username = username;
        this.passwordHash = passwordHash;
        this.salt = salt;
    }
}