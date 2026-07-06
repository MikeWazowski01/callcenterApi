using Encryptacion.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Encryptacion.Service
{
    public class DesencryptacionService : IDesencryptacionService
    {
        private const int KeySize = 32;
        private const int IvSize = 16;

        private readonly string _valor;
        private readonly string _key;
        // Recibimos la llave de forma segura desde la API
        public DesencryptacionService(string valor,string key)
        {

            _valor = valor;
            _key = key;
        }


        public string DesencryptarValor(string valor, string key)
        {
            if (string.IsNullOrEmpty(valor)) return "";

             key = key.Replace("L", "1");
             key = key.Replace("0", "#");
             key = key.Replace("S", "5");
             key = key.Replace("T", "7");
             key = key.Replace("*", "&&");

            byte[] resultadoCompleto = Convert.FromBase64String(valor);
            byte[] llave = DerivarLlave(key);

            using (var aes = Aes.Create())
            {
                aes.Key = llave;
                aes.Mode = CipherMode.CBC;

                // Extraer el IV del inicio del arreglo
                byte[] iv = new byte[IvSize];
                Buffer.BlockCopy(resultadoCompleto, 0, iv, 0, IvSize);
                aes.IV = iv;

                // Extraer el texto encriptado real (restando el tamaño del IV)
                int tamañoTextoCifrado = resultadoCompleto.Length - IvSize;
                byte[] textoCifrado = new byte[tamañoTextoCifrado];
                Buffer.BlockCopy(resultadoCompleto, IvSize, textoCifrado, 0, tamañoTextoCifrado);

                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(textoCifrado, 0, textoCifrado.Length);
                        cs.FlushFinalBlock();
                    }

                    return Encoding.UTF8.GetString(ms.ToArray());
                }
            }
        }
        private static byte[] DerivarLlave(string claveSecreta)
        {
            // Usamos una sal fija para la derivación (en un escenario ideal, la sal también varía)
            byte[] sal = Encoding.UTF8.GetBytes("SalFijaParaAsegurar256Bits");

            // PBKDF2 estira la contraseña usando SHA256 a través de 50,000 iteraciones
            using (var pbkdf2 = new Rfc2898DeriveBytes(claveSecreta, sal, 50000, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(KeySize);
            }
        }
    }
}
