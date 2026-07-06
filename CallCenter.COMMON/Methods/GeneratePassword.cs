using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.Common.Methods
{
    public static class GeneratePassword
    {
        // Key y IV de 16 bytes (AES-128)
        private static readonly byte[] key = Encoding.UTF8.GetBytes("KEYCALL_CENTER$CLA8EX$CN$V$");
        private static readonly byte[] iv = Encoding.UTF8.GetBytes("IVCALLCENTER$C1A8EX$CN$V$");

        public static void CreatePasswordHash(string password, out byte[] pSalt, out byte[] pHash)
        {
            using (var hmac = new HMACSHA512())
            {
                pSalt = hmac.Key;
                pHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512(passwordSalt))
            {
                var computeHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                for (int i = 0; i < computeHash.Length; i++)
                {
                    if (computeHash[i] != passwordHash[i])
                        return false;
                }
                return true;
            }
        }

        // Cifrar
        public static byte[] EncryptString(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(plainText);
            }
            return ms.ToArray();
        }

        // Desencriptar
        public static string DecryptString(byte[] cipherText)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream(cipherText);
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }



    }
}
