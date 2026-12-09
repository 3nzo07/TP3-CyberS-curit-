// https://crackstation.net/
// https://www.mscs.dal.ca/~selinger/md5collision/

using System;
using System.Security.Cryptography;
using System.Text;
namespace consoleApp
{
    class DonneesSecurite
    {
        public static string Encrypter(string input)
        {
            using Aes aes = Aes.Create();
            aes.Key = ObtenirCle();
            aes.GenerateIV(); // Nouveau IV a chaque appel

            byte[] clair = Encoding.UTF8.GetBytes(input);
            byte[] chiffre = aes.EncryptCbc(clair, aes.IV); // Encryption mode CBC

            //colle IV devant le texte chiffré 
            byte[] resultat = new byte[aes.IV.Length + chiffre.Length];
            Buffer.BlockCopy(aes.IV, 0, resultat, 0, aes.IV.Length);
            Buffer.BlockCopy(chiffre, 0, resultat, aes.IV.Length, chiffre.Length);

            return Convert.ToBase64String(resultat);
        }



        public static string Decrypter(string input)
        {
            byte[] donnees = Convert.FromBase64String(input);
            byte[] iv = donnees[..16];   // les 16 premiers octets
            byte[] chiffre = donnees[16..];   // le reste

            using Aes aes = Aes.Create();
            aes.Key = ObtenirCle();
            return Encoding.UTF8.GetString(aes.DecryptCbc(chiffre, iv));
        }

        // fonctions permettant le hachage des mots de passe
        public static string HacherLeMotDePasse(string input)
        {
            return Hachage.HacherMotDePasse(input);
            // Utilise la chaîne d'entrée pour calculer le hachage MD5
            /*using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes); // Requiert .NET 5+
            }*/
        }
        
        public static bool VerifierLeMotDePasse(string motDePasse, string hache)
        {
            // Calcule le hachage MD5 du mot de passe fourni et le compare avec le haché stocké
            //return hache == HacherLeMotDePasse(motDePasse);
            return Hachage.VerifierMotDePasse(motDePasse, hache);
        }
        

        private static byte[] ObtenirCle()
        {
            //TODO remettre le bon code
            //string cleBase64 = Environment.GetEnvironmentVariable("NAS_AES_KEY");
            string cleBase64 = "nqinpYRq1BzdexvnMI4Ave9gsSD339+ZfjAupDZTl6o=";
            if (string.IsNullOrEmpty(cleBase64))
            {
                throw new InvalidOperationException("Variable Manquante ou non trouvé");

            }
            byte[] cle = Convert.FromBase64String(cleBase64);
            if(cle.Length != 32)
            {
                throw new InvalidOperationException("La clé doit faire 32 octets (AES-256).");
            }
            return cle;
        }
    }
}
