using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace DigitalSignatureLab
{
    
    public static class DigitalSignature
    {
        private static readonly string CspContainerName = "RsaContainer";

       
        public static void GenerateKeys(string publicKeyPath)
        {
            var cspParams = new CspParameters
            {
                KeyContainerName = CspContainerName,
                Flags = CspProviderFlags.UseMachineKeyStore
            };

            using (var rsa = new RSACryptoServiceProvider(2048, cspParams))
            {
                rsa.PersistKeyInCsp = true;   
                File.WriteAllText(publicKeyPath, rsa.ToXmlString(false)); 
            }
        }
        public static byte[] SignData(byte[] dataToSign)
        {
            var cspParams = new CspParameters
            {
                KeyContainerName = CspContainerName,
                Flags = CspProviderFlags.UseMachineKeyStore
            };

            using (var rsa = new RSACryptoServiceProvider(2048, cspParams))
            {
                rsa.PersistKeyInCsp = true; 

                var rsaFormatter = new RSAPKCS1SignatureFormatter(rsa);
                rsaFormatter.SetHashAlgorithm(nameof(SHA512));

                byte[] hashOfData;
                using (var sha512 = SHA512.Create())
                {
                    hashOfData = sha512.ComputeHash(dataToSign);
                }

                return rsaFormatter.CreateSignature(hashOfData);
            }
        }

        
        public static bool VerifySignature(string publicKeyPath, byte[] data, byte[] signature)
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;
                rsa.FromXmlString(File.ReadAllText(publicKeyPath));

                var rsaDeformatter = new RSAPKCS1SignatureDeformatter(rsa);
                rsaDeformatter.SetHashAlgorithm(nameof(SHA512));

                byte[] hashOfData;
                using (var sha512 = SHA512.Create())
                {
                    hashOfData = sha512.ComputeHash(data);
                }

                return rsaDeformatter.VerifySignature(hashOfData, signature);
            }
        }
    }

    class Program
    {
        const string PublicKeyFile = "public_key.xml";
        const string MessageFile = "message.txt";
        const string SignatureFile = "signature.txt";

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("1 - згенерувати ключі");
            Console.WriteLine("2 - підписати повідомлення");
            Console.WriteLine("3 - перевірити ЕЦП");
            Console.Write("Оберіть дію: ");

            switch (Console.ReadLine())
            {
                case "1":
                    DigitalSignature.GenerateKeys(PublicKeyFile);
                    Console.WriteLine($"Ключі створено. Відкритий ключ збережено у {PublicKeyFile}, закритий - у контейнері.");
                    break;

                case "2":
                    {
                        byte[] data = File.ReadAllBytes(MessageFile);
                        byte[] signature = DigitalSignature.SignData(data);
                        File.WriteAllText(SignatureFile, Convert.ToBase64String(signature));
                        Console.WriteLine($"Повідомлення підписано. ЕЦП збережено у {SignatureFile}.");
                        break;
                    }

                case "3":
                    {
                        byte[] data = File.ReadAllBytes(MessageFile);
                        byte[] signature = Convert.FromBase64String(File.ReadAllText(SignatureFile));
                        bool isValid = DigitalSignature.VerifySignature(PublicKeyFile, data, signature);
                        Console.WriteLine(isValid ? "ЕЦП ВІРНИЙ: документ автентичний і не змінювався."
                                                  : "ЕЦП НЕВІРНИЙ: документ змінено або підпис не відповідає.");
                        break;
                    }

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }

            Console.WriteLine("\nНатисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}