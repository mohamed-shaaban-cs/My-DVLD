using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.IO;
namespace DVLD
{
    public class clsCryptoHelper
    {
        public static string AESEncrypt(string Plaintext, string Key)
        {
            // return the Encryption Text
            using (var aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(Key);
                aes.IV = new byte[aes.BlockSize / 8];


                ICryptoTransform encryptor = aes.CreateEncryptor();

                using (var msEncrypt = new System.IO.MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (var swEnrypt = new StreamWriter(csEncrypt))
                    {
                        swEnrypt.Write(Plaintext);
                    }

                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }

        public static string AESDecrypt(string cipherText, string Key)
        {

            byte[] encryptedBytes = Convert.FromBase64String(cipherText);
            using (var aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(Key);
                aes.IV = new byte[aes.BlockSize / 8];
                ICryptoTransform decryptor = aes.CreateDecryptor();

                using (var msDecrypt = new System.IO.MemoryStream(Convert.FromBase64String(cipherText)))
                using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (var srEnrypt = new StreamReader(csDecrypt))
                {
                    return srEnrypt.ReadToEnd();
                }

            }
        }
    }
}

