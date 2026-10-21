using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public enum QrKind
    {
        /// <summary>The code holds a member ID (current cards).</summary>
        Member,
        /// <summary>The code holds a policy number (older cards issued before the switch).</summary>
        Policy
    }

    /// <summary>What a verified member card QR code contained.</summary>
    public class QrScanResult
    {
        public QrKind Kind { get; private set; }
        public int Number { get; private set; }

        public QrScanResult(QrKind kind, int number)
        {
            Kind = kind;
            Number = number;
        }
    }

    /// <summary>
    /// Member card QR payload.
    ///
    ///   Current cards:  MGOB|M|memberId|signature
    ///   Older cards:    MGOB|policyNumber|signature   (still accepted)
    ///
    /// The signature is an HMAC of the data using QrSecret, so the desktop app can reject
    /// any QR code that was not issued by Mgobhozi. The card holds a member ID, not a policy
    /// number, so it stays valid when a member changes plan. The web project needs the same
    /// class (change only the namespace) and the same QrSecret value.
    /// </summary>
    public static class QrPayload
    {
        private const string Prefix = "MGOB";
        private const string MemberTag = "M";

        private static string Sign(string data)
        {
            string secret = ConfigurationManager.AppSettings["QrSecret"];
            if (string.IsNullOrEmpty(secret))
                throw new InvalidOperationException("QrSecret is missing from app.config.");

            byte[] key = Encoding.UTF8.GetBytes(secret);
            using (var hmac = new HMACSHA256(key))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hash, 0, 4).Replace("-", "");
            }
        }

        /// <summary>Builds the text that goes into a member's QR code.</summary>
        public static string BuildMember(int memberId)
        {
            return Prefix + "|" + MemberTag + "|" + memberId + "|" + Sign(MemberTag + "|" + memberId);
        }

        /// <summary>
        /// Checks the signature and returns what the code holds.
        /// Returns false for anything that was not issued by Mgobhozi.
        /// </summary>
        public static bool TryParse(string text, out QrScanResult result)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string[] parts = text.Trim().Split('|');
            if (parts.Length < 3 || parts[0] != Prefix) return false;

            // Current card: MGOB|M|memberId|signature
            if (parts.Length == 4 && parts[1] == MemberTag)
            {
                int memberId;
                if (!int.TryParse(parts[2], out memberId) || memberId <= 0) return false;

                if (!string.Equals(parts[3], Sign(MemberTag + "|" + memberId), StringComparison.OrdinalIgnoreCase))
                    return false;

                result = new QrScanResult(QrKind.Member, memberId);
                return true;
            }

            // Older card: MGOB|policyNumber|signature
            if (parts.Length == 3)
            {
                int policyNumber;
                if (!int.TryParse(parts[1], out policyNumber) || policyNumber <= 0) return false;

                if (!string.Equals(parts[2], Sign(policyNumber.ToString()), StringComparison.OrdinalIgnoreCase))
                    return false;

                result = new QrScanResult(QrKind.Policy, policyNumber);
                return true;
            }

            return false;
        }
    }
}