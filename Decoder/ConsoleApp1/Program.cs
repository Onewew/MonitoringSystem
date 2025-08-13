using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string plainText = "Hello, world!";
            byte[] key = Encoding.UTF8.GetBytes("MySecretKey12345");
            byte[] iv = Encoding.UTF8.GetBytes("MyInitialization");
            int count;
            string[] data = new string[50];

            //string fileName = "moncfg.txt";
            //string searchDirectory = @"U:\";
            string filePath = "U:\\Download\\ConsoleApp1\\moncfg.txt";
            //U:\Download\ConsoleApp1

            //string filePath = FindFile(searchDirectory, fileName);

            if (!string.IsNullOrEmpty(filePath))
            {
                Console.WriteLine($"Файл найден: {filePath}");
            }
            else
            {
                Console.WriteLine("Файл не найден.");
                return;
            }
            try
            {
                string[] lines = File.ReadAllLines(filePath);

                using (StreamWriter writer = new StreamWriter("encrypted.txt", false))
                {
                    foreach (string line in lines)
                    {
                        byte[] encryptedBytes = Encrypt(line, key, iv);
                        writer.WriteLine(Convert.ToBase64String(encryptedBytes));
                    }
                }

                Console.WriteLine("Шифрование файла выполнено успешно.");

                count = 0;
                using (StreamReader reader = new StreamReader("encrypted.txt"))
                {
                    using (StreamWriter decodedWriter = new StreamWriter("decoded.txt"))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            byte[] decodedBytes = Convert.FromBase64String(line);
                            string decodedData = Decrypt(decodedBytes, key, iv);
                            decodedWriter.WriteLine(decodedData);
                            data[count] = decodedData;
                            count++;
                        }
                        SaveToDatabase(data);
                    }
                }

                //string encodedData = File.ReadAllText("encrypted.txt");

                //// Декодирование данных
                //byte[] decodedBytes = Convert.FromBase64String(encodedData);
                //string decodedData = Decrypt(decodedBytes, key, iv);

                //// Сохранение расшифрованных данных в файл
                //File.WriteAllText("decoded.txt", decodedData);

                Console.WriteLine("Декодирование и сохранение файла выполнено успешно.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка доступа к файлу: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }

            //Console.WriteLine("Original text: " + plainText);
            //Console.WriteLine("Encrypted Text: " + Convert.ToBase64String(encryptedBytes));
            //Console.WriteLine("Decrypted Text: " + decryptedText);
            Console.Write("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        public static byte[] Encrypt(string plainText, byte[] key, byte[] iv)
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

        //byte[] encryptedBytes;
        //byte[] encryptedBytes = Encrypt(plainText, key, iv);
        //string decryptedText = Decrypt(encryptedBytes, key, iv);

        //try
        //{
        //    using (StreamWriter writer = new StreamWriter("encrypted.txt", false))
        //    {
        //        writer.Write(Convert.ToBase64String(encryptedBytes));
        //    }
        //}
        //catch (IOException ex)
        //{
        //    Console.WriteLine($"Ошибка доступа к файлу: {ex.Message}");
        //    return;
        //}
        //catch (Exception ex)
        //{
        //    Console.WriteLine($"Произошла ошибка: {ex.Message}");
        //    return;
        //}

        static void SaveToDatabase(string[] data)
        {
            string insertSql;
            if (data[5] == "Grom1" || data[5] == "Grom2" || data[5] == "Grom3" || data[5] == "Sokl1" || data[5] == "Sokl2" || data[5] == "Sokl3")
            {
                insertSql = $"INSERT INTO Manufactory1 (MachineName,WorkMode,SystemState,MUSP,CONP,ASPEPN,SPEPNREQ,REAZ,COMU,CEFA," +
                    $"SwitchJOG,SwitchSpindle,SwitchFeed,SpindleSpeed,Feed,ProgramName,NumberProgramBlock,ToolNumber,CorrectorToolNumber," +
                    $"MachineDownTime) VALUES ('{data[5]}','{data[8]}','{data[9]}','{data[10]}','{data[11]}','{data[12]}','{data[13]}','{data[14]}'," +
                    $"'{data[15]}','{data[16]}','{data[17]}','{data[18]}','{data[19]}','{data[20]}','{data[23]}','{data[24]}','{data[25]}','{data[26]}','{data[27]}','{data[28]}')";
                DBConnection.Query(insertSql);
            }
            else if (data[5] == "Bebr1" || data[5] == "Bebr2" || data[5] == "Bebr3" || data[5] == "Ejik1" || data[5] == "Ejik2" || data[5] == "Ejik3")
            {
                insertSql = $"INSERT INTO Manufactory1 (MachineName,WorkMode,SystemState,MUSP,CONP,ASPEPN,SPEPNREQ,REAZ,COMU,CEFA," +
                    $"SwitchJOG,SwitchSpindle,SwitchFeed,SpindleSpeed,Feed,ProgramName,NumberProgramBlock,ToolNumber,CorrectorToolNumber," +
                    $"MachineDownTime) VALUES ('{data[5]}','{data[8]}','{data[9]}','{data[10]}','{data[11]}','{data[12]}','{data[13]}','{data[14]}'," +
                    $"'{data[15]}','{data[16]}','{data[17]}','{data[18]}','{data[19]}','{data[20]}','{data[23]}','{data[24]}','{data[25]}','{data[26]}','{data[27]}','{data[28]}')";
                DBConnection.Query(insertSql);
            }
            else if (data[5] == "Groza1" || data[5] == "Groza2" || data[5] == "Groza3" || data[5] == "Volk1" || data[5] == "Volk2" || data[5] == "Volk3")
            {
                insertSql = $"INSERT INTO Manufactory1 (MachineName,WorkMode,SystemState,MUSP,CONP,ASPEPN,SPEPNREQ,REAZ,COMU,CEFA," +
                    $"SwitchJOG,SwitchSpindle,SwitchFeed,SpindleSpeed,Feed,ProgramName,NumberProgramBlock,ToolNumber,CorrectorToolNumber," +
                    $"MachineDownTime) VALUES ('{data[5]}','{data[8]}','{data[9]}','{data[10]}','{data[11]}','{data[12]}','{data[13]}','{data[14]}'," +
                    $"'{data[15]}','{data[16]}','{data[17]}','{data[18]}','{data[19]}','{data[20]}','{data[23]}','{data[24]}','{data[25]}','{data[26]}','{data[27]}','{data[28]}')";
                DBConnection.Query(insertSql);
            }
        }

        static string FindFile(string searchDirectory, string fileName)
        {
            try
            {
                string[] files = Directory.GetFiles(searchDirectory, fileName, SearchOption.AllDirectories);

                if (files.Length > 0)
                {
                    return files[0];
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Ошибка доступа к директории: {searchDirectory}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при поиске файла: {ex.Message}");
            }

            return null;
        }

        public static string Decrypt(byte[] encryptedBytes, byte[] key, byte[] iv)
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
                            Console.WriteLine(decryptedText);
                        }
                    }
                }
            }

            return decryptedText;
        }
    }
}
