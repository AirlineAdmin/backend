using System.Security.Cryptography;

namespace AirlineAdmin.User.API.Utils;

public static class RsaUtils
{
    /// <summary>
    /// Generates both private and public RSA keys, and writes them to the current working directory
    /// </summary>
    /// <param name="overwriteExisting">if set to true, existing rsa keys will be overwritten, defaults to false</param>
    private static void GenerateRsaKeys(bool overwriteExisting = false)
    {
        var pubKeyLoc = Environment.CurrentDirectory + "/rsaPublicKey";
        var privateKeyLoc = Environment.CurrentDirectory + "/rsaPrivateKey";
        
        using RSA rsa = RSA.Create();
        rsa.KeySize = 3072;

        if (File.Exists(pubKeyLoc) && !overwriteExisting)
            return;
        
        var publicKey = rsa.ExportRSAPublicKeyPem();
        
        File.WriteAllLines(pubKeyLoc, [publicKey]);

        
        if (File.Exists(privateKeyLoc) && !overwriteExisting)
            return;
        
        var privateKey = rsa.ExportRSAPrivateKeyPem();
        
        File.WriteAllLines(privateKeyLoc, [privateKey]);
    }
    
    
    /// <summary>
    /// Loads the RSA key from the specified path
    /// </summary>
    /// <param name="rsaKeyPath">The path of the rsa key</param>
    /// <returns>An RSA object containing the key</returns>
    public static RSA LoadRsaKey(string rsaKeyPath)
    {
        var rsa = RSA.Create();
        if (!File.Exists(rsaKeyPath))
        {
            GenerateRsaKeys();
        }
        var pemContents = File.ReadAllText(rsaKeyPath);
        rsa.ImportFromPem(pemContents);

        return rsa;
    }
}