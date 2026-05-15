using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    internal class StaffSession
    {
       
        private static StaffSession _instance;

        public static StaffSession Current
        {
            get
            {
                if (_instance == null)
                    _instance = new StaffSession();
                return _instance;
            }
        }

        
        private StaffSession() { }
   
        public int StaffID { get; set; }
        public int BranchID { get; set; }
        public string Role { get; set; }
        public string StaffName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string EmailAddress { get; set; }
        public string IsActive { get; set; }
        public string EmploymentStatus { get; set; }
        public string IDNumber { get; set; }
        public string ContactNumber { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime? DateEmployed { get; set; }
        public DateTime? UpdatedAt { get; set; }

        
        public string FullName => $"{StaffName} {LastName}";

       
        public bool IsLoggedIn => StaffID > 0;

        // Role checks - use anywhere in app
        public bool IsAdmin => Role?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true;
        public bool IsManager => Role?.Equals("Manager", StringComparison.OrdinalIgnoreCase) == true;

        
        public void Clear()
        {
            _instance = null;
        }

       
        public override string ToString()
        {
            return $"StaffID: {StaffID} | Name: {FullName} | Role: {Role} | Branch: {BranchID} | Active: {IsActive}";
        }
    }
}
