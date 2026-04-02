namespace full_project_drivers.test
{
    partial class testsForm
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
            this.scheduleTests1 = new full_project_drivers.test.scheduleTests();
            this.SuspendLayout();
            // 
            // scheduleTests1
            // 
            this.scheduleTests1.Location = new System.Drawing.Point(2, 2);
            this.scheduleTests1.Name = "scheduleTests1";
            this.scheduleTests1.Size = new System.Drawing.Size(474, 633);
            this.scheduleTests1.TabIndex = 0;
            // 
            // testsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(466, 608);
            this.Controls.Add(this.scheduleTests1);
            this.Name = "testsForm";
            this.Text = "testsForm";
            this.Load += new System.EventHandler(this.testsForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private scheduleTests scheduleTests1;
    }
}