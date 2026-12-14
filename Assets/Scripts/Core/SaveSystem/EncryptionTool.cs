using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class EncryptionTool
{
    private static string privateKey = "1234567890123456";

    private static string secretIV = "12345678";

    public static string Encrypt(string plainText)
    {
        byte[] key = Encoding.Unicode.GetBytes(privateKey);
        byte[] iv = Encoding.Unicode.GetBytes(secretIV);

        using (Aes aes = Aes.Create())
        {
            using (var encryptor = aes.CreateEncryptor(key, iv))
            {
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (var sw = new StreamWriter(cs)) { sw.Write(plainText); }
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }
    }

    public static string Decrypt(string cipherText)
    {
        byte[] key = Encoding.Unicode.GetBytes(privateKey);
        byte[] iv = Encoding.Unicode.GetBytes(secretIV);

        using (Aes aes = Aes.Create())
        {
            using (var decryptor = aes.CreateDecryptor(key, iv))
            {
                using (var ms = new MemoryStream(Convert.FromBase64String(cipherText)))
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (var sr = new StreamReader(cs)) { return sr.ReadToEnd(); }
                    }
                }
            }
        }
    }
}
