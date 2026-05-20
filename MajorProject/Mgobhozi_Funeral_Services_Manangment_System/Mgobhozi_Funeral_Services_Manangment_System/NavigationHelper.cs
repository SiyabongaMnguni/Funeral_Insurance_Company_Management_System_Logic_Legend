using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    /// <summary>
    /// Central navigation helper.
    /// 
    /// Every form in the application calls NavigationHelper.OpenInMdi(this, new XForm())
    /// instead of form.ShowDialog() or form.Show().
    /// This guarantees every form opens maximised inside the MDI container
    /// and the previous child is closed automatically.
    /// </summary>
    internal static class NavigationHelper
    {
        /// <summary>The top-level MDI parent (Menu form). Set once on application start.</summary>
        public static Form MdiParentForm { get; set; }

        // ── Open a form as the only visible MDI child ────────────────────────────
        /// <summary>
        /// Closes all current MDI children, then opens <paramref name="destination"/>
        /// maximised inside the MDI container.
        /// </summary>
        public static void OpenInMdi(Form destination)
        {
            if (MdiParentForm == null) return;

            // Close every existing child
            foreach (Form child in MdiParentForm.MdiChildren)
                child.Close();

            destination.MdiParent = MdiParentForm;
            destination.WindowState = FormWindowState.Maximized;
            destination.FormBorderStyle = FormBorderStyle.None;
            destination.Dock = DockStyle.Fill;
            destination.FormBorderStyle = FormBorderStyle.None;
            destination.Show();
        }

        // ── Open a form as a child but keep the caller open ──────────────────────
        /// <summary>
        /// Opens <paramref name="destination"/> inside the MDI container without
        /// closing the current child.  Use this when a display form opens an
        /// add/edit form and needs to refresh itself when the child closes.
        /// </summary>
        public static void OpenInMdiKeepParent(Form destination)
        {
            if (MdiParentForm == null) return;

            destination.MdiParent = MdiParentForm;
            destination.WindowState = FormWindowState.Maximized;
            destination.FormBorderStyle = FormBorderStyle.None;
            destination.Dock = DockStyle.Fill;
            destination.Show();
        }
    }
}