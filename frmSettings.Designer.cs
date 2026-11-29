namespace Check_Point_Manager
{
    partial class frmSettings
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
            this.btnResetNewYear = new System.Windows.Forms.Button();
            this.lblResetNewYearTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnResetNewYear
            // 
            this.btnResetNewYear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnResetNewYear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnResetNewYear.FlatAppearance.BorderSize = 0;
            this.btnResetNewYear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnResetNewYear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnResetNewYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetNewYear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetNewYear.ForeColor = System.Drawing.Color.White;
            this.btnResetNewYear.Image = global::Check_Point_Manager.Properties.Resources.settings_42;
            this.btnResetNewYear.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnResetNewYear.Location = new System.Drawing.Point(227, 12);
            this.btnResetNewYear.Name = "btnResetNewYear";
            this.btnResetNewYear.Size = new System.Drawing.Size(93, 66);
            this.btnResetNewYear.TabIndex = 40;
            this.btnResetNewYear.Text = "New Year";
            this.btnResetNewYear.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnResetNewYear.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnResetNewYear.UseVisualStyleBackColor = false;
            this.btnResetNewYear.Click += new System.EventHandler(this.btnResetNewYear_Click);
            // 
            // lblResetNewYearTitle
            // 
            this.lblResetNewYearTitle.AutoSize = true;
            this.lblResetNewYearTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResetNewYearTitle.Location = new System.Drawing.Point(12, 31);
            this.lblResetNewYearTitle.Name = "lblResetNewYearTitle";
            this.lblResetNewYearTitle.Size = new System.Drawing.Size(159, 25);
            this.lblResetNewYearTitle.TabIndex = 41;
            this.lblResetNewYearTitle.Text = "Reset New Near :";
            // 
            // frmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(342, 422);
            this.Controls.Add(this.lblResetNewYearTitle);
            this.Controls.Add(this.btnResetNewYear);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "frmSettings";
            this.Text = "frmSettings";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnResetNewYear;
        private System.Windows.Forms.Label lblResetNewYearTitle;
    }
}