using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    const int Variant = 6;   

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine(" Шифрування даних ");
            Console.WriteLine("1. Шифрування з випадковим ключем (завдання 1)");
            Console.WriteLine("2. Шифрування з ключем із пароля (завдання 2)");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;
            if (choice != "1" && choice != "2")
            {
                Console.WriteLine("Невірний вибір.\n");
                continue;
            }

            string algName = ChooseAlgorithm();
            if (algName == null) continue;

            Console.Write("Введіть текст для шифрування: ");
            string text = Console.ReadLine() ?? "";

            if (choice == "1")
                RunWithRandomKey(algName, text);
            else
                RunWithPassword(algName, text);

            Console.WriteLine();
        }
    }

    static string ChooseAlgorithm()
    {
        Console.WriteLine("Оберіть алгоритм:");
        Console.WriteLine("1. DES");
        Console.WriteLine("2.AES");
        Console.WriteLine("3. Triple DES");
        Console.Write("Ваш вибір: ");
        switch (Console.ReadLine())
        {
            case "1": return "DES";
            case "2": return "TripleDES";
            case "3": return "AES";
            default:
                Console.WriteLine("Невірний вибір алгоритму.\n");
                return null;
        }
    }

    //  Завдання 1: випадковий ключ і вектор ініціалізації 
    static void RunWithRandomKey(string algName, string text)
    {
        using var alg = Create(algName);
        alg.GenerateKey();   
        alg.GenerateIV();    

        byte[] enc = Encrypt(alg, Encoding.UTF8.GetBytes(text));
        Console.WriteLine("Зашифрований текст (Base64): " + Convert.ToBase64String(enc));

        
        string dec = Encoding.UTF8.GetString(Decrypt(alg, enc));
        Console.WriteLine("Розшифрований текст: " + dec);
    }

    //  Завдання 2: ключ і вектор із пароля 
    static void RunWithPassword(string algName, string text)
    {
        Console.Write("Введіть пароль: ");
        string password = Console.ReadLine() ?? "";

        int iterations = Variant * 10000;
        byte[] salt = RandomBytes(16);

        using var encAlg = Create(algName);
        SetKeyAndIvFromPassword(encAlg, password, salt, iterations);
        byte[] enc = Encrypt(encAlg, Encoding.UTF8.GetBytes(text));
        Console.WriteLine("Зашифрований текст (Base64): " + Convert.ToBase64String(enc));
        Console.WriteLine("Сіль (Base64): " + Convert.ToBase64String(salt));

       
        Console.WriteLine("\nДля розшифрування введіть:");
        Console.Write("Пароль: ");
        string decPassword = Console.ReadLine() ?? "";
        Console.Write("Сіль (Base64): ");
        byte[] decSalt = Convert.FromBase64String(Console.ReadLine() ?? "");
        Console.Write("Зашифрований текст (Base64): ");
        byte[] decData = Convert.FromBase64String(Console.ReadLine() ?? "");

        try
        {
            using var decAlg = Create(algName);
            SetKeyAndIvFromPassword(decAlg, decPassword, decSalt, iterations);
            string dec = Encoding.UTF8.GetString(Decrypt(decAlg, decData));
            Console.WriteLine("Розшифрований текст: " + dec);
        }
        catch (CryptographicException)
        {
            Console.WriteLine("Помилка розшифрування: невірний пароль, сіль або дані.");
        }
    }

    static SymmetricAlgorithm Create(string name)
    {
        switch (name)
        {
            case "DES": return DES.Create();
            case "TripleDES": return TripleDES.Create();
            default: return Aes.Create();
        }
    }

    static byte[] Encrypt(SymmetricAlgorithm alg, byte[] data)
    {
        using var encryptor = alg.CreateEncryptor();
        return encryptor.TransformFinalBlock(data, 0, data.Length);
    }

    static byte[] Decrypt(SymmetricAlgorithm alg, byte[] data)
    {
        using var decryptor = alg.CreateDecryptor();
        return decryptor.TransformFinalBlock(data, 0, data.Length);
    }

    static void SetKeyAndIvFromPassword(SymmetricAlgorithm alg, string password, byte[] salt, int iterations)
    {
        using var kdf = new Rfc2898DeriveBytes(password, salt, iterations);
        alg.Key = kdf.GetBytes(alg.Key.Length);
        alg.IV = kdf.GetBytes(alg.IV.Length);
    }

    static byte[] RandomBytes(int length)
    {
        var bytes = new byte[length];
        RandomNumberGenerator.Fill(bytes);
        return bytes;
    }
}