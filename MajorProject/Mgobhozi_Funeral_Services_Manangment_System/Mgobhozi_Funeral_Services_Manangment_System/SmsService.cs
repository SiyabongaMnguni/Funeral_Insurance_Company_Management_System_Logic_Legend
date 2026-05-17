using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public class SmsService
    {
        // ── Twilio Credentials ────────────────────────────────────────
        // Get these from: https://console.twilio.com
        // Dashboard → Account Info
        private const string ACCOUNT_SID = "AC68e3c5fbb17b36b5166ac48c54467794"; // Your Account SID
        private const string AUTH_TOKEN = "2d6a6b741484cf55a8fde263717e6b6f";               // Your Auth Token
        private const string FROM_NUMBER = "+27631277826";                       // Your Twilio phone number

        // Twilio REST API URL
        private static string API_URL =>
            $"https://api.twilio.com/2010-04-01/Accounts/{ACCOUNT_SID}/Messages.json";

        // ═════════════════════════════════════════════════════════════
        // 1. MEMBER ADDED
        // ═════════════════════════════════════════════════════════════
        public static async Task<bool> SendMemberAddedSmsAsync(
            string cellNumber,
            string firstName,
            string lastName,
            string memberNumber,
            string branchName)
        {
            string message =
                $"Dear {firstName} {lastName},\n\n" +
                $"Welcome to Mgobhozi Funeral Services!\n" +
                $"Your membership has been registered.\n\n" +
                $"Member No : {memberNumber}\n" +
                $"Branch    : {branchName}\n" +
                $"Date      : {DateTime.Now:dd MMM yyyy}\n\n" +
                $"Thank you for choosing us.\n" +
                $"- Mgobhozi Funeral Services";

            return await SendSmsAsync(cellNumber, message);
        }

        // ═════════════════════════════════════════════════════════════
        // 2. MEMBER UPDATED
        // ═════════════════════════════════════════════════════════════
        public static async Task<bool> SendMemberUpdatedSmsAsync(
            string cellNumber,
            string firstName,
            string lastName,
            string memberNumber,
            string branchName)
        {
            string message =
                $"Dear {firstName} {lastName},\n\n" +
                $"Your Mgobhozi Funeral Services\n" +
                $"membership has been updated.\n\n" +
                $"Member No  : {memberNumber}\n" +
                $"Branch     : {branchName}\n" +
                $"Updated On : {DateTime.Now:dd MMM yyyy HH:mm}\n" +
                $"Updated By : {StaffSession.Current.FullName}\n\n" +
                $"If this was not expected,\n" +
                $"please contact your branch.\n" +
                $"- Mgobhozi Funeral Services";

            return await SendSmsAsync(cellNumber, message);
        }

        // ═════════════════════════════════════════════════════════════
        // 3. MEMBER ARCHIVED / DEACTIVATED
        // ═════════════════════════════════════════════════════════════
        public static async Task<bool> SendMemberArchivedSmsAsync(
            string cellNumber,
            string firstName,
            string lastName,
            string memberNumber,
            string branchName)
        {
            string message =
                $"Dear {firstName} {lastName},\n\n" +
                $"Your Mgobhozi Funeral Services\n" +
                $"membership has been deactivated.\n\n" +
                $"Member No   : {memberNumber}\n" +
                $"Branch      : {branchName}\n" +
                $"Deactivated : {DateTime.Now:dd MMM yyyy HH:mm}\n\n" +
                $"For queries please contact\n" +
                $"your nearest branch.\n" +
                $"- Mgobhozi Funeral Services";

            return await SendSmsAsync(cellNumber, message);
        }

        // ═════════════════════════════════════════════════════════════
        // 4. DEPENDENT UPDATED
        // ═════════════════════════════════════════════════════════════
        public static async Task<bool> SendDependentUpdatedSmsAsync(
            string cellNumber,
            string memberFirstName,
            string memberLastName,
            string dependentFirstName,
            string dependentLastName,
            string memberNumber)
        {
            string message =
                $"Dear {memberFirstName} {memberLastName},\n\n" +
                $"Your dependent's details have\n" +
                $"been updated on your policy.\n\n" +
                $"Dependent  : {dependentFirstName} {dependentLastName}\n" +
                $"Member No  : {memberNumber}\n" +
                $"Updated On : {DateTime.Now:dd MMM yyyy HH:mm}\n" +
                $"Updated By : {StaffSession.Current.FullName}\n\n" +
                $"If this was not expected,\n" +
                $"please contact your branch.\n" +
                $"- Mgobhozi Funeral Services";

            return await SendSmsAsync(cellNumber, message);
        }

        // ═════════════════════════════════════════════════════════════
        // 5. BENEFICIARY UPDATED
        // ═════════════════════════════════════════════════════════════
        public static async Task<bool> SendBeneficiaryUpdatedSmsAsync(
            string cellNumber,
            string memberFirstName,
            string memberLastName,
            string beneficiaryFirstName,
            string beneficiaryLastName,
            string memberNumber)
        {
            string message =
                $"Dear {memberFirstName} {memberLastName},\n\n" +
                $"Your beneficiary details have\n" +
                $"been updated on your policy.\n\n" +
                $"Beneficiary : {beneficiaryFirstName} {beneficiaryLastName}\n" +
                $"Member No   : {memberNumber}\n" +
                $"Updated On  : {DateTime.Now:dd MMM yyyy HH:mm}\n" +
                $"Updated By  : {StaffSession.Current.FullName}\n\n" +
                $"If this was not expected,\n" +
                $"please contact your branch.\n" +
                $"- Mgobhozi Funeral Services";

            return await SendSmsAsync(cellNumber, message);
        }

        // ═════════════════════════════════════════════════════════════
        // TEST METHOD
        // ═════════════════════════════════════════════════════════════
        public static async Task<bool> TestSmsAsync()
        {
            // Change this to your own number to test
            string testNumber = "+27631277826";

            bool sent = await SendMemberAddedSmsAsync(
                cellNumber: testNumber,
                firstName: "Test",
                lastName: "Member",
                memberNumber: "MEM-TEST-001",
                branchName: "Ladysmith Main Branch");

            if (sent)
                MessageBox.Show(
                    $"✅ SMS sent successfully to {testNumber}\n\nCheck your phone now.",
                    "SMS Test — Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(
                    "❌ SMS failed.\n\nCheck your Twilio credentials in SmsService.cs\n\n" +
                    "Make sure:\n" +
                    "1. ACCOUNT_SID is correct\n" +
                    "2. AUTH_TOKEN is correct\n" +
                    "3. FROM_NUMBER is your Twilio number\n" +
                    "4. Your Twilio trial account has the recipient number verified",
                    "SMS Test — Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

            return sent;
        }

        // ═════════════════════════════════════════════════════════════
        // CORE SEND — Twilio REST API
        // ═════════════════════════════════════════════════════════════
        private static async Task<bool> SendSmsAsync(string toNumber, string message)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Twilio uses Basic Auth with AccountSid:AuthToken
                    string credentials = Convert.ToBase64String(
                        Encoding.UTF8.GetBytes($"{ACCOUNT_SID}:{AUTH_TOKEN}"));

                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Basic", credentials);

                    // Twilio expects form-encoded data (not JSON)
                    var data = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("To",   FormatSANumber(toNumber)),
                        new KeyValuePair<string, string>("From", FROM_NUMBER),
                        new KeyValuePair<string, string>("Body", message)
                    };

                    var formContent = new FormUrlEncodedContent(data);
                    HttpResponseMessage response = await client.PostAsync(API_URL, formContent);

                    if (!response.IsSuccessStatusCode)
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show(
                            "Twilio Error:\n\n" +
                            "Status: " + (int)response.StatusCode + " " + response.StatusCode +
                            "\n\nDetails: " + error,
                            "SMS Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }

                    return response.IsSuccessStatusCode;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "SMS Error:\n\n" + ex.Message,
                    "SMS Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        // ═════════════════════════════════════════════════════════════
        // FORMAT SA NUMBER  082... → +2782...
        // ═════════════════════════════════════════════════════════════
        private static string FormatSANumber(string number)
        {
            number = number.Trim().Replace(" ", "").Replace("-", "");

            if (number.StartsWith("0") && number.Length == 10)
                return "+27" + number.Substring(1);

            if (number.StartsWith("27") && number.Length == 11)
                return "+" + number;

            if (number.StartsWith("+27"))
                return number;

            return number;
        }

        // ═════════════════════════════════════════════════════════════
        // SHARED FEEDBACK
        // ═════════════════════════════════════════════════════════════
        public static void ShowSmsResult(bool smsSent, string action,
            string memberName, string number)
        {
            if (smsSent)
                MessageBox.Show(
                    $"{action} successfully!\n\n" +
                    $"SMS sent to {memberName}\n({number})",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(
                    $"{action} successfully!\n\n" +
                    $"Note: SMS could not be sent to {memberName}.\n" +
                    $"Please notify them manually.",
                    $"{action} — SMS Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}