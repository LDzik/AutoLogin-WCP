using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

// namespace LWCredentialProvider
// {
    public class UserManager
    {
        public const string Separator = "\u2561";

        public string DecodeData(string encodedDataHex, string keyHex, string nonceHex)
        {
            if (string.IsNullOrEmpty(encodedDataHex))
                return "";

            byte[] encodedData = HexStringToByteArray(encodedDataHex);
            byte[] key = HexStringToByteArray(keyHex);
            byte[] nonce = HexStringToByteArray(nonceHex);

            // Assuming tag size of 16 bytes and it's appended to ciphertext
            int tagSize = 16;
            if (encodedData.Length < tagSize)
            {
                throw new ArgumentException("Invalid encoded data length.");
            }

            int ciphertextSize = encodedData.Length - tagSize;

            byte[] ciphertext = new byte[ciphertextSize];
            byte[] tag = new byte[tagSize];

            Array.Copy(encodedData, 0, ciphertext, 0, ciphertextSize);
            Array.Copy(encodedData, ciphertextSize, tag, 0, tagSize);

            byte[] plaintextBytes = new byte[ciphertextSize];

            using (AesGcm aesGcm = new AesGcm(key, tagSize))
            {
                aesGcm.Decrypt(nonce, ciphertext, tag, plaintextBytes);
            }
            
            return Encoding.UTF8.GetString(plaintextBytes);
        }


        public string EncodeData(string username, string password, string keyHex, string nonceHex)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return "";

            string dataText = username + Separator + password;

            byte[] key = HexStringToByteArray(keyHex);
            byte[] nonce = HexStringToByteArray(nonceHex);
            byte[] plaintextBytes = Encoding.UTF8.GetBytes(dataText);

            int tagSize = 16;
            byte[] ciphertext = new byte[plaintextBytes.Length];
            byte[] tag = new byte[tagSize];

            using (AesGcm aesGcm = new AesGcm(key, tagSize))
            {
                aesGcm.Encrypt(nonce, plaintextBytes, ciphertext, tag);
            }

            byte[] result = new byte[ciphertext.Length + tag.Length];
            Array.Copy(ciphertext, 0, result, 0, ciphertext.Length);
            Array.Copy(tag, 0, result, ciphertext.Length, tag.Length);

            return BitConverter.ToString(result).Replace("-", "");
        }

        private byte[] HexStringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                            .Where(x => x % 2 == 0)
                            .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                            .ToArray();
        }
    }
// }
