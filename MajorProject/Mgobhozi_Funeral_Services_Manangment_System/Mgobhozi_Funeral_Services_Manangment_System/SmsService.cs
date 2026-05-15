using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    public class SmsService
    {
        // ── BulkSMS Credentials ───────────────────────────────────────
        private const string API_URL = "https://api.bulksms.com/v1/messages";
        private const string USERNAME = "your_bulksms_username";
        private const string PASSWORD = "your_bulksms_password";
        private const string SENDER = "MgobhoziFun";

        // ─────────────────────────────────────────────────────────────
        // 1. MEMBER ADDED
        // ─────────────────────────────────────────────────────────────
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

        // ─────────────────────────────────────────────────────────────
        // 2. MEMBER UPDATED
        // ─────────────────────────────────────────────────────────────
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

        // ─────────────────────────────────────────────────────────────
        // 3. MEMBER ARCHIVED
        // ─────────────────────────────────────────────────────────────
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

        // ─────────────────────────────────────────────────────────────
        // 4. DEPENDENT UPDATED
        // ─────────────────────────────────────────────────────────────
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

        // ─────────────────────────────────────────────────────────────
        // 5. BENEFICIARY UPDATED
        // ─────────────────────────────────────────────────────────────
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

        // ─────────────────────────────────────────────────────────────
        // Core Send — used by all methods above
        // ─────────────────────────────────────────────────────────────
        private static async Task<bool> SendSmsAsync(string toNumber, string message)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string credentials = Convert.ToBase64String(
                        Encoding.UTF8.GetBytes($"{USERNAME}:{PASSWORD}"));
                    client.DefaultRequestHeaders.Add(
                        "Authorization", $"Basic {credentials}");

                    var payload = new
                    {
                        to = FormatSANumber(toNumber),
                        body = message,
                        from = SENDER,
                        encoding = "TEXT"
                    };

                    string json = JsonConvert.SerializeObject(payload);
                    var content = new StringContent(
                        json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response =
                        await client.PostAsync(API_URL, content);

                    return response.IsSuccessStatusCode;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SMS Error: {ex.Message}");
                return false;
            }
        }

        // ─────────────────────────────────────────────────────────────
        // Format SA Number: 082... → +2782...
        // ─────────────────────────────────────────────────────────────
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

        // ─────────────────────────────────────────────────────────────
        // Shared Feedback — call after every action
        // ─────────────────────────────────────────────────────────────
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
                    $"{action} - SMS Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}