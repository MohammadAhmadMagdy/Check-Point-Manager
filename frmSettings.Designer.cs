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
            this.btnResetNewYear.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetNewYear.ForeColor = System.Drawing.Color.White;
            this.btnResetNewYear.Image = global::Check_Point_Manager.Properties.Resources.event_repeat_58dp_FFFFFF_FILL0_wght400_GRAD0_opsz48;
            this.btnResetNewYear.Location = new System.Drawing.Point(31, 12);
            this.btnResetNewYear.Name = "btnResetNewYear";
            this.btnResetNewYear.Size = new System.Drawing.Size(294, 78);
            this.btnResetNewYear.TabIndex = 40;
            this.btnResetNewYear.Text = "Reset New Year";
            this.btnResetNewYear.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnResetNewYear.UseVisualStyleBackColor = false;
            this.btnResetNewYear.Click += new System.EventHandler(this.btnResetNewYear_Click);
            // 
            // frmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(356, 422);
            this.Controls.Add(this.btnResetNewYear);
            this.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "frmSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Settings";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnResetNewYear;
    }
}