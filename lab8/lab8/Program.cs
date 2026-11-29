using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;


public class User
{
    public string Login { get; set; }
    public string PasswordHash { get; set; }
    public string Salt { get; set; }
    public string[] Roles { get; set; }
}


public class Protector
{

    private static Dictionary<string, User> _users = new Dictionary<string, User>();


    public static User Register(string userName, string password, string[] roles = null)
    {

        if (_users.ContainsKey(userName))
            throw new InvalidOperationException($"Користувач '{userName}' вже зареєстрований.");


        byte[] saltBytes = new byte[16];
        using (var rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(saltBytes);
        }


        string hash = ComputeHash(password, saltBytes);


        var user = new User
        {
            Login = userName,
            PasswordHash = hash,
            Salt = Convert.ToBase64String(saltBytes),
            Roles = roles ?? new string[0]
        };
        _users.Add(userName, user);
        return user;
    }


    public static bool CheckPassword(string userName, string password)
    {

        if (!_users.ContainsKey(userName))
            return false;

        User user = _users[userName];


        string hash = ComputeHash(password, Convert.FromBase64String(user.Salt));


        return hash == user.PasswordHash;
    }


    public static void LogIn(string userName, string password)
    {

        if (CheckPassword(userName, password))
        {

            var identity = new GenericIdentity(userName, "OIBAuth");


            var principal = new GenericPrincipal(identity, _users[userName].Roles);


            Thread.CurrentPrincipal = principal;
        }
        else
        {
            throw new SecurityException($"Невірний логін або пароль для користувача '{userName}'.");
        }
    }


    public static void OnlyForAdminsFeature()
    {

        if (Thread.CurrentPrincipal == null)
            throw new SecurityException("Thread.CurrentPrincipal не може бути null.");


        if (!Thread.CurrentPrincipal.IsInRole("Admins"))
            throw new SecurityException("Користувач має бути членом групи Admins, щоб отримати доступ до цієї функції.");

        Console.WriteLine("У вас є доступ до цієї захищеної функції.");
    }


    private static string ComputeHash(string password, byte[] salt)
    {
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000))
        {
            return Convert.ToBase64String(pbkdf2.GetBytes(32));
        }
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;


        Protector.Register("alice", "Alice_123!", new[] { "Admins", "Users" });
        Protector.Register("bob", "Bob_456!", new[] { "Managers" });
        Protector.Register("carol", "Carol_789!", new[] { "Users" });
        Protector.Register("dave", "Dave_000!", new string[0]);

        Console.WriteLine("Реєстрація завершена \n");


        TryAccess("alice", "Alice_123!");
        TryAccess("bob", "Bob_456!");
        TryAccess("carol", "Carol_789!");
        TryAccess("dave", "Dave_000!");


        TryAccess("alice", "wrong_password");
    }

    static void TryAccess(string userName, string password)
    {
        Console.WriteLine($"--- Вхід: {userName} ---");
        try
        {
            Protector.LogIn(userName, password);
            Console.WriteLine($"Поточний користувач: {Thread.CurrentPrincipal.Identity.Name}, " +
                              $"автентифікований: {Thread.CurrentPrincipal.Identity.IsAuthenticated}");

            Protector.OnlyForAdminsFeature();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.GetType()}: {ex.Message}");
        }
        Console.WriteLine();
    }
}