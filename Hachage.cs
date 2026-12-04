using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using BCryptNet = BCrypt.Net.BCrypt;


namespace consoleApp
{
    public static class Hachage
    {
        public static string HacherMotDePasse(string motdepasse)
        {
            // Le sel est généré automatiquement et stocké dans le hachage
            return BCryptNet.HashPassword(motdepasse, workFactor: 12);
        }

        public static bool VerifierMotDePasse(string motdepasse, string hachage)
        {
            return BCryptNet.Verify(motdepasse, hachage);
        }
    }
}
