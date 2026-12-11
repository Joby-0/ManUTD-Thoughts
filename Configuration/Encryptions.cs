using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
 

using Configuration.Options;

namespace Configuration;

public class Encryptions
{
    private readonly AesEncryptionOptions _aesOption;

    public Encryptions(IOptions<AesEncryptionOptions> aesOptions)
    {
        _aesOption = aesOptions.Value;

        if (string.IsNullOrEmpty(_aesOption.Key))
            throw new InvalidOperationException("AesEncryption:Key is missing from configuration.");
        if (string.IsNullOrEmpty(_aesOption.Salt))
            throw new InvalidOperationException("AesEncryption:Salt is missing from configuration.");

        _aesOption.HashKey(Pbkdf2HashToBytes);
    }

    public string AesEncryptToBase64<T>(T sourceToEncrypt)
    {
        byte[] plaintext = Encoding.UTF8.GetBytes(
            JsonConvert.SerializeObject(sourceToEncrypt));

        byte[] nonce = RandomNumberGenerator.GetBytes(12);
        byte[] tag = new byte[16];
        byte[] ciphertext = new byte[plaintext.Length];

        using (var aes = new AesGcm(_aesOption.KeyHash, tag.Length))
        {
            aes.Encrypt(nonce, plaintext, ciphertext, tag);
        }

        // Format: Nonce + Tag + Ciphertext
        byte[] result = new byte[nonce.Length + tag.Length + ciphertext.Length];

        Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, result, nonce.Length, tag.Length);
        Buffer.BlockCopy(ciphertext, 0, result, nonce.Length + tag.Length, ciphertext.Length);

        return Convert.ToBase64String(result);
    }

    public T AesDecryptFromBase64<T>(string encryptedBase64)
    {
        byte[] fullBytes = Convert.FromBase64String(encryptedBase64);

        const int nonceSize = 12;
        const int tagSize = 16;

        if (fullBytes.Length < nonceSize + tagSize)
            throw new CryptographicException("Invalid encrypted data.");

        byte[] nonce = fullBytes[..nonceSize];
        byte[] tag = fullBytes[nonceSize..(nonceSize + tagSize)];
        byte[] ciphertext = fullBytes[(nonceSize + tagSize)..];

        byte[] plaintext = new byte[ciphertext.Length];

        using (var aes = new AesGcm(_aesOption.KeyHash, tagSize))
        {
            aes.Decrypt(nonce, ciphertext, tag, plaintext);
        }

        string decryptedString = Encoding.UTF8.GetString(plaintext);

        return JsonConvert.DeserializeObject<T>(decryptedString)!;
    }

    public byte[] Pbkdf2HashToBytes(int nrBytes, string password)
    {
        byte[] registeredPasswordKeyDerivation = KeyDerivation.Pbkdf2(
            password: password,
            salt: Encoding.UTF8.GetBytes(_aesOption.Salt),
            prf: KeyDerivationPrf.HMACSHA512,
            iterationCount: _aesOption.Iterations,
            numBytesRequested: nrBytes);

        return registeredPasswordKeyDerivation;
    }

    public string EncryptPasswordToBase64(string password)
    {
        //Hash a password using salt and streching
        byte[] encrypted = Pbkdf2HashToBytes(64, password);
        return Convert.ToBase64String(encrypted);
    }

}