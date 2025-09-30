using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public class AesEncryption
{
    // Clave y IV estáticos en formato Base64
    private static readonly string base64Key = "4dT1z2ZmOQK+WiP8F4s7gZAtOPh5+5wF+RQd6RMIiIM="; // 32 bytes (256 bits) clave en Base64
    private static readonly string base64Iv = "nVkwDUBGs5MEH9D5th2cfQ=="; // 16 bytes (128 bits) IV en Base64

   
    public static string Encrypt(string plainText)
    {
        byte[] key = Convert.FromBase64String(base64Key);
        byte[] iv = Convert.FromBase64String(base64Iv);

        if (key.Length != 32)
        {
            throw new ArgumentException("La clave debe tener 32 bytes para AES-256.");
        }

        if (iv.Length != 16)
        {
            throw new ArgumentException("El IV debe tener 16 bytes.");
        }

        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = key;
            aesAlg.IV = iv;

            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(plainText);
                    }
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }
    }

    public static string Decrypt(string cipherText)
    {
        byte[] key = Convert.FromBase64String(base64Key);
        byte[] iv = Convert.FromBase64String(base64Iv);

        if (key.Length != 32)
        {
            throw new ArgumentException("La clave debe tener 32 bytes para AES-256.");
        }

        if (iv.Length != 16)
        {
            throw new ArgumentException("El IV debe tener 16 bytes.");
        }

        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = key;
            aesAlg.IV = iv;

            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText)))
            {
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
        }
    }
}
