using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    private static readonly string CspContainerName = "RsaContainer";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        AssignNewKey();

        while (true)
        {
            Console.WriteLine("\n1 - Зберегти мій відкритий ключ у файл");
            Console.WriteLine("2 - Зашифрувати повідомлення для іншого студента");
            Console.WriteLine("3 - Розшифрувати повідомлення з файлу");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Ім'я файлу для відкритого ключа (наприклад, Ivanov.xml): ");
                    SavePublicKey(Console.ReadLine());
                    Console.WriteLine("Відкритий ключ збережено.");
                    break;

                case "2":
                    Console.Write("Шлях до файлу відкритого ключа отримувача: ");
                    string publicKeyPath = Console.ReadLine();
                    Console.Write("Введіть повідомлення (вітання): ");
                    byte[] data = Encoding.UTF8.GetBytes(Console.ReadLine());
                    Console.Write("Ім'я файлу для зашифрованого повідомлення: ");
                    string cipherPath = Console.ReadLine();

                    EncryptData(publicKeyPath, data, cipherPath);
                    Console.WriteLine("Повідомлення зашифровано та збережено у файл.");
                    break;

                case "3":
                    Console.Write("Шлях до файлу із зашифрованим повідомленням: ");
                    byte[] plain = DecryptData(Console.ReadLine());
                    Console.WriteLine("Розшифроване повідомлення: " + Encoding.UTF8.GetString(plain));
                    break;

                case "0":
                    return;
            }
        }
    }

    
    public static void AssignNewKey()
    {
        var cspParameters = new CspParameters(1)
        {
            KeyContainerName = CspContainerName,
            Flags = CspProviderFlags.UseMachineKeyStore,
            ProviderName = "Microsoft Strong Cryptographic Provider"
        };

        using (var rsa = new RSACryptoServiceProvider(2048, cspParameters))
        {
            rsa.PersistKeyInCsp = true;
        }
    }

  
    public static void SavePublicKey(string publicKeyPath)
    {
        var cspParams = new CspParameters
        {
            KeyContainerName = CspContainerName,
            Flags = CspProviderFlags.UseMachineKeyStore
        };

        using (var rsa = new RSACryptoServiceProvider(cspParams))
        {
            rsa.PersistKeyInCsp = true;
            File.WriteAllText(publicKeyPath, rsa.ToXmlString(false));
        }
    }

    
    public static void EncryptData(string publicKeyPath, byte[] dataToEncrypt, string cipherTextPath)
    {
        byte[] cipherBytes;

        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            rsa.FromXmlString(File.ReadAllText(publicKeyPath));
            cipherBytes = rsa.Encrypt(dataToEncrypt, true);
        }

        File.WriteAllBytes(cipherTextPath, cipherBytes);
    }

  
    public static byte[] DecryptData(string cipherTextPath)
    {
        byte[] cipherBytes = File.ReadAllBytes(cipherTextPath);

        var cspParams = new CspParameters
        {
            KeyContainerName = CspContainerName,
            Flags = CspProviderFlags.UseMachineKeyStore
        };

        using (var rsa = new RSACryptoServiceProvider(cspParams))
        {
            rsa.PersistKeyInCsp = true;
            return rsa.Decrypt(cipherBytes, true);
        }
    }
}