using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CheckPointBusinessLayer;

namespace Check_Point_Manager
{
    public partial class frmSettings : Form
    {
        public frmSettings()
        {
            InitializeComponent();
        }

        private async void btnResetNewYear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "This will permanently delete all check history records.\n\n" +
                    "Make sure you have a backup before proceeding.\n\nAre you sure?",
                    "Start New Year",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            btnResetNewYear.Enabled = false;   
            this.Cursor = Cursors.WaitCursor;

            try
            {
                var Prep = await Task.Run(() =>
                {
                    DataTable dtChecks = clsCheck.LoadAllChecks();
                    DataTable dtGroups = clsGroup.LoadAllGroupsInfo();

                    if (dtChecks.Rows.Count == 0)
                        return (Status: "empty", Path: (string)null, Count: 0);

                    if (!clsUtil.BackupDatabaseNow("PreNewYear"))
                        return (Status: "backupFailed", Path: (string)null, Count: 0);

                    string Path = clsUtil.ExportCheckHistoryReport(dtChecks, dtGroups);
                    return (Status: "ok", Path: Path, Count: dtChecks.Rows.Count);
                });


                if (Prep.Status == "empty")
                {
                    MessageBox.Show("No check records to archive.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (Prep.Status == "backupFailed")
                {
                    MessageBox.Show("Backup failed. Nothing was deleted.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(Prep.Path) { UseShellExecute = true });

   
                this.Cursor = Cursors.Default;

                if (MessageBox.Show(
                        $"Backup and report saved.\n\n{Prep.Count} check record(s) will be permanently deleted.\n\n" +
                        "Have you reviewed/printed the report and want to proceed?",
                        "Start New Year",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

  
                this.Cursor = Cursors.WaitCursor;
                await Task.Run(() => clsCheck.ResetCheckHistory());

                MessageBox.Show("New year started ✅", "Done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Operation failed. If the error occurred before the delete step, " +
                    "nothing was deleted.\n\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;    
                btnResetNewYear.Enabled = true;
            }
        }
    }
}
