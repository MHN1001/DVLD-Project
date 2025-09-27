using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.Security.Cryptography;


public class clsUtil
{
    public static string GenerateGUID()
    {

        // Generate a new GUID
        Guid newGuid = Guid.NewGuid();

        // convert the GUID to a string
        return newGuid.ToString();

    }

    public static bool CreateFolderIfDoesNotExist(string FolderPath)
    {

        // Check if the folder exists
        if(!Directory.Exists(FolderPath))
        {
            try
            {
                // If it doesn't exist, create the folder
                Directory.CreateDirectory(FolderPath);
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error creating folder: " + ex.Message);
                return false;
            }
        }

        return true;
    }

    public static string ReplaceFileNameWithGUID(string sourceFile)
    {
        // Full file name. Change your file name   
        string fileName = sourceFile;
        FileInfo File_info = new FileInfo(fileName);
        string extn = File_info.Extension;
        return GenerateGUID() + extn;

    }

    public static bool CopyImageToProjectImagesFolder(ref string sourceFile)
    {
        // this funciton will copy the image to the
        // project images foldr after renaming it
        // with GUID with the same extention, then it will update the sourceFileName with the new name.

        string DestinationFolder = @"C:\DVLD - People Images\";

        if(!CreateFolderIfDoesNotExist(DestinationFolder))
        {
            return false;
        }

        string destinationFile = DestinationFolder + ReplaceFileNameWithGUID(sourceFile);

        try
        {
            File.Copy(sourceFile, destinationFile, true);

        }
        catch(IOException iox)
        {
            MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        sourceFile = destinationFile;
        return true;
    }

    public static string HashingPassword(string Password)
    {
        using(SHA256 SHA = SHA256.Create())
        {
            byte[] HashByte = SHA.ComputeHash(Encoding.UTF8.GetBytes(Password));

            return BitConverter.ToString(HashByte).Replace("-", "").ToLower();
        }
    }

    //Symmetric Encryption

    //Encryption method using AES(Advanced encryption standard)
    public static string SymmetricEncrypt(string plainText, string key)
    {
        using(Aes aesAlg = Aes.Create())
        {
            // Set the key and IV for AES encryption
            aesAlg.Key = Encoding.UTF8.GetBytes(key);
            aesAlg.IV = new byte[aesAlg.BlockSize / 8];


            // Create an encryptor
            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);


            // Encrypt the data
            using(var msEncrypt = new System.IO.MemoryStream())
            {
                using(var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                using(var swEncrypt = new System.IO.StreamWriter(csEncrypt))
                {
                    swEncrypt.Write(plainText);
                }


                // Return the encrypted data as a Base64-encoded string
                return Convert.ToBase64String(msEncrypt.ToArray());
            }
        }
    }

    //Decryption method using AES(Advanced encryption standard)
    public static string SymmetricDecrypt(string cipherText, string key)
    {
        using(Aes aesAlg = Aes.Create())
        {
            // Set the key and IV for AES decryption
            aesAlg.Key = Encoding.UTF8.GetBytes(key);
            aesAlg.IV = new byte[aesAlg.BlockSize / 8];


            // Create a decryptor
            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);


            // Decrypt the data
            using(var msDecrypt = new System.IO.MemoryStream(Convert.FromBase64String(cipherText)))
            using(var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
            using(var srDecrypt = new System.IO.StreamReader(csDecrypt))
            {
                // Read the decrypted data from the StreamReader
                return srDecrypt.ReadToEnd();
            }
        }
    }



    //Asymmetric Encryption
    //try
    //    {
    //        //generate public and private key pair by RSAcryptoServiceProvider
    //        using(RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
    //        {
    //            string PublicKey = rsa.ToXmlString(false);
    //            string PrivateKey = rsa.ToXmlString(true);
    //        }
    //    }

    //    catch(Exception ex)
    //    {
    //        Console.WriteLine($"An unexpected error occurred: {ex.Message}");
    //        Console.ReadKey();
    //    }
    //}
    public static string AsymmetricEncrypt(string plainText, string publicKey)
    {
        try
        {
            using(RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(publicKey);


                byte[] encryptedData = rsa.Encrypt(Encoding.UTF8.GetBytes(plainText), false);
                return Convert.ToBase64String(encryptedData);
            }
        }
        catch(CryptographicException ex)
        {
            Console.WriteLine($"Encryption error: {ex.Message}");
            throw; // Rethrow the exception to be caught in the Main method
        }
    }
    public static string AsymmetricDecrypt(string cipherText, string privateKey)
    {
        try
        {
            using(RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(privateKey);


                byte[] encryptedData = Convert.FromBase64String(cipherText);
                byte[] decryptedData = rsa.Decrypt(encryptedData, false);


                return Encoding.UTF8.GetString(decryptedData);
            }
        }
        catch(CryptographicException ex)
        {
            Console.WriteLine($"Decryption error: {ex.Message}");
            throw; // Rethrow the exception to be caught in the Main method
        }
    }
}

