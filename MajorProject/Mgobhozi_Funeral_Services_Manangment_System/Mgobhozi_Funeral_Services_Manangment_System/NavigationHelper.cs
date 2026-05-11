using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    internal class NavigationHelper
    {
        public static Form MdiParentForm { get; set; }

        /// <summary>
        /// Opens any form as a maximized MDI child, closing the current one.
        /// </summary>
        public static void NavigateTo(Form destination, Form currentForm = null)
        {
            if (MdiParentForm == null) return;

            destination.MdiParent = MdiParentForm;
            destination.WindowState = FormWindowState.Maximized;

            currentForm?.Close();  // close the caller if provided
            destination.Show();
        }
    }
}
