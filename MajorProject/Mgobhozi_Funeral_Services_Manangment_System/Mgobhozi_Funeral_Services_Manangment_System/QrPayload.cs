using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    /// <summary>
    /// Member card QR payload: "MGOB|policyNumber|signature".
    /// The signature is an HMAC of the policy number using QrSecret, so the desktop app
    /// can reject any QR code that the Mgobhozi web portal did not issue.
    /// The web project needs the same class (change only the namespace) and the same QrSecret value.
    /// </summary>
    public static class QrPayload
    {
        private const string Prefix = "MGOB";

        private static string Sign(int policyNumber)
        {
            string secret = ConfigurationManager.AppSettings["QrSecret"];
            if (string.IsNullOrEmpty(secret))
                throw new InvalidOperationException("QrSecret is missing from app.config.");

            byte[] key = Encoding.UTF8.GetBytes(secret);
            using (var hmac = new HMACSHA256(key))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(policyNumber.ToString()));
                return BitConverter.ToString(hash, 0, 4).Replace("-", "");
            }
        }

        public static string Build(int policyNumber)
        {
            return Prefix + "|" + policyNumber + "|" + Sign(policyNumber);
        }

        public static bool TryParse(string text, out int policyNumber)
        {
            policyNumber = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string[] parts = text.Trim().Split('|');
            if (parts.Length != 3 || parts[0] != Prefix) return false;
            if (!int.TryParse(parts[1], out policyNumber)) return false;

            return string.Equals(parts[2], Sign(policyNumber), StringComparison.OrdinalIgnoreCase);
        }
    }
}
