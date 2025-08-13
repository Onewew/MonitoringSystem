using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace TestingDecryptor
{
    public class Program
    {
        public byte[] Encrypt(string plainText, byte[] key, byte[] iv)
        {
            byte[] encryptedBytes;

            using (AesCryptoServiceProvider aesProvider = new AesCryptoServiceProvider())
            {
                aesProvider.Key = key;
                aesProvider.IV = iv;

                ICryptoTransform encryptor = aesProvider.CreateEncryptor(aesProvider.Key, aesProvider.IV);

                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(plainBytes, 0, plainBytes.Length);
                        cryptoStream.FlushFinalBlock();
                    }

                    encryptedBytes = memoryStream.ToArray();
                }
            }

            return encryptedBytes;
        }

        public string Decrypt(byte[] encryptedBytes, byte[] key, byte[] iv)
        {
            string decryptedText;

            using (AesCryptoServiceProvider aesProvider = new AesCryptoServiceProvider())
            {
                aesProvider.Key = key;
                aesProvider.IV = iv;

                ICryptoTransform decryptor = aesProvider.CreateDecryptor(aesProvider.Key, aesProvider.IV);

                using (MemoryStream memoryStream = new MemoryStream(encryptedBytes))
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader(cryptoStream))
                        {
                            decryptedText = streamReader.ReadToEnd();
                        }
                    }
                }
            }

            return decryptedText;
        }
    }


    [TestClass]
    public class DecryptorTest
    {
        [TestMethod]
        public void Decrypting()
        {
            Program program = new Program();

            byte[] key1 = Encoding.UTF8.GetBytes("MySecretKey12345");
            byte[] key2 = Encoding.UTF8.GetBytes("MyDontSecretkeys");

            byte[] iv1 = Encoding.UTF8.GetBytes("MyInitialization");
            byte[] iv2 = Encoding.UTF8.GetBytes("NoInitialization");

            byte[] result1_1 = program.Encrypt("Hello, world!", key1, iv2);
            byte[] result2_1 = program.Encrypt("Hello, world!", key2, iv1);

            string result1_2 = program.Decrypt(result1_1, key1, iv2);
            string result2_2 = program.Decrypt(result2_1, key2, iv1);
            
            foreach (byte b in result1_1) 
            { 
                Console.WriteLine("1:" + b.ToString("X2") + " ");
            }
            Console.Write(result1_2 + "\n");

            foreach (byte b in result2_1)
            {
                Console.WriteLine("2:" + b.ToString("X2") + " ");
            }
            Console.Write(result2_2);

            Assert.AreEqual(result1_2, result2_2);
        }
    }
}
