using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    private static RSAParameters _publicKey;
    private static RSAParameters _privateKey;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        AssignNewKey();

        Console.Write("Введіть повідомлення: ");
        string message = Console.ReadLine();

        byte[] encrypted = EncryptData(Encoding.UTF8.GetBytes(message));
        Console.WriteLine("Зашифровано (Base64): " + Convert.ToBase64String(encrypted));

        byte[] decrypted = DecryptData(encrypted);
        Console.WriteLine("Розшифровано: " + Encoding.UTF8.GetString(decrypted));

        Console.ReadKey();
    }

    // Генерація пари ключів 
    public static void AssignNewKey()
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            _publicKey = rsa.ExportParameters(false);
            _privateKey = rsa.ExportParameters(true);
        }
    }

    public static byte[] EncryptData(byte[] dataToEncrypt)
    {
        byte[] cypherBytes;
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            rsa.ImportParameters(_publicKey);
            cypherBytes = rsa.Encrypt(dataToEncrypt, true);
        }
        return cypherBytes;
    }

    public static byte[] DecryptData(byte[] dataToDecrypt)
    {
        byte[] plainBytes;
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            rsa.ImportParameters(_privateKey);
            plainBytes = rsa.Decrypt(dataToDecrypt, true);
        }
        return plainBytes;
    }
}
