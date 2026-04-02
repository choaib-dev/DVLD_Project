namespace full_project_drivers.dri_liseness
{
    partial class ShowLicHistory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.personDetail1 = new full_project_drivers.personDetail();
            this.driHistory1 = new full_project_drivers.dri_liseness.DriHistory();
            this.SuspendLayout();
            // 
            // personDetail1
            // 
            this.personDetail1.Location = new System.Drawing.Point(12, 12);
            this.personDetail1.Name = "personDetail1";
            this.personDetail1.personID = 0;
            this.personDetail1.Size = new System.Drawing.Size(607, 275);
            this.personDetail1.TabIndex = 0;
            // 
            // driHistory1
            // 
            this.driHistory1.Location = new System.Drawing.Point(-1, 270);
            this.driHistory1.Name = "driHistory1";
            this.driHistory1.Size = new System.Drawing.Size(716, 311);
            this.driHistory1.TabIndex = 1;
            // 
            // ShowLicHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(731, 593);
            this.Controls.Add(this.driHistory1);
            this.Controls.Add(this.personDetail1);
            this.Name = "ShowLicHistory";
            this.Text = "ShowLicHistory";
            this.Load += new System.EventHandler(this.ShowLicHistory_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private personDetail personDetail1;
        private DriHistory driHistory1;
    }
}