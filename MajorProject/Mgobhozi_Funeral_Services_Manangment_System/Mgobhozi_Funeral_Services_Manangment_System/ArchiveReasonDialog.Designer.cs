// ArchiveReasonDialog.Designer.cs
namespace Mgobhozi_Funeral_Services_Manangment_System
{
    partial class ArchiveReasonDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblInstruction = new System.Windows.Forms.Label();
            this.cmbReason = new System.Windows.Forms.ComboBox();
            this.lblOther = new System.Windows.Forms.Label();
            this.txtOtherReason = new System.Windows.Forms.TextBox();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // ── lblInstruction ───────────────────────────────────────────
            this.lblInstruction.AutoSize = false;
            this.lblInstruction.Location = new System.Drawing.Point(20, 20);
            this.lblInstruction.Name = "lblInstruction";
            this.lblInstruction.Size = new System.Drawing.Size(370, 45);
            this.lblInstruction.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInstruction.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.lblInstruction.Text = "Select a reason for archiving:";

            // ── cmbReason ────────────────────────────────────────────────
            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.Location = new System.Drawing.Point(20, 75);
            this.cmbReason.Name = "cmbReason";
            this.cmbReason.Size = new System.Drawing.Size(370, 28);
            this.cmbReason.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReason.SelectedIndexChanged += new System.EventHandler(this.cmbReason_SelectedIndexChanged);

            // ── lblOther ─────────────────────────────────────────────────
            this.lblOther.AutoSize = false;
            this.lblOther.Location = new System.Drawing.Point(20, 115);
            this.lblOther.Name = "lblOther";
            this.lblOther.Size = new System.Drawing.Size(370, 20);
            this.lblOther.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOther.Text = "Please specify:";
            this.lblOther.Visible = false;

            // ── txtOtherReason ───────────────────────────────────────────
            this.txtOtherReason.Location = new System.Drawing.Point(20, 138);
            this.txtOtherReason.Name = "txtOtherReason";
            this.txtOtherReason.Size = new System.Drawing.Size(370, 28);
            this.txtOtherReason.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtOtherReason.MaxLength = 100;
            this.txtOtherReason.Visible = false;

            // ── btnCancel ────────────────────────────────────────────────
            this.btnCancel.Location = new System.Drawing.Point(70, 200);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 36);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 220, 220);
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // ── btnConfirm ───────────────────────────────────────────────
            this.btnConfirm.Location = new System.Drawing.Point(210, 200);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(140, 36);
            this.btnConfirm.Text = "Archive Staff";
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);

            // ── Form ─────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 260);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ArchiveReasonDialog";
            this.Text = "Archive Staff Member";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblInstruction);
            this.Controls.Add(this.cmbReason);
            this.Controls.Add(this.lblOther);
            this.Controls.Add(this.txtOtherReason);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirm);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.ComboBox cmbReason;
        private System.Windows.Forms.Label lblOther;
        private System.Windows.Forms.TextBox txtOtherReason;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}