using CAPICOM;
using GostCryptography.Gost_R3410;
using GostCryptography.Gost_R3411;
using GostCryptography.Gost_28147_89;
using GostCryptography.Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.Pkcs;

namespace StatusCodeChecker.Helpers
{
    public static class Signer
    {
        public static string GenerateAttachedSignature(string messageToSign)
        {
            try
            {
                CheckEnvironment();

                return GetCadesBesSignature(messageToSign);
            }
            catch (Exception ex)
            {
                throw new Exception($"\n❌ Критическая ошибка: {ex.Message}");
            }
        }

        private static void CheckEnvironment()
        {
            Console.WriteLine("\n=== 1. ПРОВЕРКА ОКРУЖЕНИЯ ===");
            // 1.1. Проверка наличия КриптоПро CSP
            Console.WriteLine("\n[1.1] Проверка установки КриптоПро CSP...");
            try
            {
                using (var hash = new Gost_R3411_2012_512_HashAlgorithm())
                {
                    Console.WriteLine("✅ КриптоПро CSP доступен");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("КриптоПро CSP не установлен или не доступен. Ошибка: " + ex.Message);
            }
            // 1.2. Проверка наличия сертификатов
            Console.WriteLine("\n[1.2] Поиск сертификатов ГОСТ Р 34.10-2012...");
            var certificates = FindGostCertificates();

            if (certificates.Count == 0)
            {
                Console.WriteLine("⚠ Предупреждение: Не найдено сертификатов ГОСТ Р 34.10-2012");
            }
            else
            {
                Console.WriteLine($"Найдено сертификатов: {certificates.Count}");
                foreach (var cert in certificates)
                {
                    Console.WriteLine($"- {cert.SubjectName.Name} (SN: {cert.SerialNumber}, " +
                                      $"Alg: {cert.PublicKey.Oid.FriendlyName}, " +
                                      $"HasPrivateKey: {cert.HasPrivateKey})");
                }
            }
        }
        /// <summary>
        /// Демонстрация асимметричных операций: шифрование и подпись
        /// </summary>
        private static string GetCadesBesSignature(string messageToSign)
        {
            Console.WriteLine("\n=== 4. АСИММЕТРИЧНЫЕ ОПЕРАЦИИ (ГОСТ Р 34.10-2012) ===");

            // 4.1. Получаем сертификат
            Console.WriteLine("\n[4.1] Поиск сертификата ГОСТ Р 34.10-2012...");
            var cert = GetGostCertificate();

            Console.WriteLine($"Сертификат: {cert.SubjectName.Name}");
            Console.WriteLine($"Алгоритм: {cert.PublicKey.Oid.FriendlyName}");
            Console.WriteLine($"Размер ключа: {GetKeySize(cert)} бит");
            Console.WriteLine($"Действителен до: {cert.NotAfter}");

            if (!cert.HasPrivateKey)
            { 
                throw new Exception("⚠ Внимание: сертификат не содержит закрытого ключа. Некоторые операции будут недоступны.");
            }


            // 4.2. Подготовка данных
            byte[] data = System.Text.Encoding.UTF8.GetBytes(messageToSign);
            
           Console.WriteLine("\n Создание и проверка электронной подписи...");
           return CreateSignature(cert, data);
           
        }

        /// <summary>
        /// Поиск сертификатов ГОСТ Р 34.10-2012 в хранилищах
        /// </summary>
        private static X509Certificate2Collection FindGostCertificates()
        {
            var store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly);

            var certificates = new X509Certificate2Collection();

            // OID для ГОСТ Р 34.10-2012 (256 бит)
            const string GOST_3410_2012_256_OID = "1.2.643.7.1.1.1.1";
            // OID для ГОСТ Р 34.10-2012 (512 бит)
            const string GOST_3410_2012_512_OID = "1.2.643.7.1.1.1.2";

            foreach (var cert in store.Certificates)
            {
                if (cert.PublicKey.Oid.Value == GOST_3410_2012_256_OID ||
                    cert.PublicKey.Oid.Value == GOST_3410_2012_512_OID)
                {
                    certificates.Add(cert);
                }
            }

            store.Close();
            return certificates;
        }

        /// <summary>
        /// Получение сертификата ГОСТ Р 34.10-2012
        /// </summary>
        private static X509Certificate2 GetGostCertificate()
        {
            var store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

            try
            {
                // OID для ГОСТ Р 34.10-2012 (256 бит)
                const string GOST_3410_2012_256_OID = "1.2.643.7.1.1.1.1";
                // OID для ГОСТ Р 34.10-2012 (512 бит)
                const string GOST_3410_2012_512_OID = "1.2.643.7.1.1.1.2";

                // Ищем сертификат с закрытым ключом
                foreach (var cert in store.Certificates)
                {
                    if ((cert.PublicKey.Oid.Value == GOST_3410_2012_256_OID ||
                         cert.PublicKey.Oid.Value == GOST_3410_2012_512_OID) &&
                        cert.NotAfter >= DateTime.Now &&
                        cert.HasPrivateKey)
                    {
                        return cert;
                    }
                }

                // Если не нашли с закрытым ключом, берем любой подходящий
                foreach (var cert in store.Certificates)
                {
                    if ((cert.PublicKey.Oid.Value == GOST_3410_2012_256_OID ||
                         cert.PublicKey.Oid.Value == GOST_3410_2012_512_OID) &&
                        cert.NotAfter >= DateTime.Now)
                    {
                        return cert;
                    }
                }

                throw new Exception("Не найден действительный сертификат ГОСТ Р 34.10-2012");
            }
            finally
            {
                store.Close();
            }
        }

        /// <summary>
        /// Определение размера ключа сертификата
        /// </summary>
        private static int GetKeySize(X509Certificate2 cert)
        {
            switch (cert.PublicKey.Oid.Value)
            {
                case "1.2.643.7.1.1.1.1": { return 256; } // ГОСТ Р 34.10-2012 (256 бит)
                case "1.2.643.7.1.1.1.2": { return 512; } // ГОСТ Р 34.10-2012 (512 бит)
                default: throw new Exception("Неизвестный алгоритм ключа");
            };
        }


        /// <summary>
        /// Создание электронной подписи
        /// </summary>
        private static string CreateSignature(X509Certificate2 cert, byte[] data)
        {
            // Создаем объект ContentInfo с содержимым файла
            var contentInfo = new ContentInfo(data);

            // Создание объекта SignedCms
            var signedCms = new SignedCms(contentInfo, true);

            // Добавляем сертификат для подписи
            CmsSigner signer = new CmsSigner(cert);

            // Подписываем CMS/CAdES-BES
            signedCms.ComputeSignature(signer, true); // False означает detached signature
            return Convert.ToBase64String(signedCms.Encode());

        }
    }

}

