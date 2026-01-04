using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace project_manager.Services;

public class EncryptionService
{
    private const int KeySize = 256;
    private const int Iterations = 10000;

    public string Encrypt(string plainText, string password)
    {
        byte[] salt = GenerateSalt();
        byte[] key = DeriveKey(password, salt);
        byte[] iv = GenerateIV();

        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        using var msEncrypt = new MemoryStream();
        using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
        using (var swEncrypt = new StreamWriter(csEncrypt))
        {
            swEncrypt.Write(plainText);
        }

        byte[] encrypted = msEncrypt.ToArray();
        byte[] result = new byte[salt.Length + iv.Length + encrypted.Length];

        Buffer.BlockCopy(salt, 0, result, 0, salt.Length);
        Buffer.BlockCopy(iv, 0, result, salt.Length, iv.Length);
        Buffer.BlockCopy(encrypted, 0, result, salt.Length + iv.Length, encrypted.Length);

        return Convert.ToBase64String(result);
    }

    public string Decrypt(string cipherText, string password)
    {
        try
        {
            byte[] fullCipher = Convert.FromBase64String(cipherText);

            byte[] salt = new byte[16];
            byte[] iv = new byte[16];
            byte[] cipher = new byte[fullCipher.Length - 32];

            Buffer.BlockCopy(fullCipher, 0, salt, 0, 16);
            Buffer.BlockCopy(fullCipher, 16, iv, 0, 16);
            Buffer.BlockCopy(fullCipher, 32, cipher, 0, cipher.Length);

            byte[] key = DeriveKey(password, salt);

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            using var msDecrypt = new MemoryStream(cipher);
            using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
            using var srDecrypt = new StreamReader(csDecrypt);

            return srDecrypt.ReadToEnd();
        }
        catch
        {
            throw new CryptographicException("Invalid password or corrupted data");
        }
    }

    private byte[] DeriveKey(string password, byte[] salt)
    {
        using var rfc2898 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        return rfc2898.GetBytes(KeySize / 8);
    }

    private byte[] GenerateSalt()
    {
        byte[] salt = new byte[16];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(salt);
        return salt;
    }

    private byte[] GenerateIV()
    {
        byte[] iv = new byte[16];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(iv);
        return iv;
    }
}
