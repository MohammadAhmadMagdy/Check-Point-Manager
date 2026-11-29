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

        private void btnResetNewYear_Click(object sender, EventArgs e)
        {

            // استخدم نفس ميثود BL التي تستدعيها frmCheckHistory._LoadAllGroupsHistory
            // (clsCheck.GetAllChecks تخمين مني للاسم، راجع السطر ~121 في frmCheckHistory.cs)
            DataTable dtChecks = clsCheck.LoadAllChecks();
            DataTable dtGroups = clsGroup.LoadAllGroupsInfo();

            if (dtChecks.Rows.Count == 0)
            {
                MessageBox.Show("No check records to archive.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 1) النسخة الاحتياطية: لو فشلت نتوقف
            if (!clsUtil.BackupDatabaseNow("PreNewYear"))
            {
                MessageBox.Show("Backup failed. Nothing was deleted.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2) التقرير: لو فشل نتوقف
            string ReportPath;
            try
            {
                ReportPath = clsUtil.ExportCheckHistoryReport(dtChecks, dtGroups);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Report failed. Nothing was deleted.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3) افتح التقرير لتراجعه وتطبعه قبل أي حذف
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(ReportPath) { UseShellExecute = true });

            // 4) تأكيد واحد بعد أن رأيت التقرير
            if (MessageBox.Show(
                    $"Backup and report saved.\n\n{dtChecks.Rows.Count} check record(s) will be permanently deleted.\n\n" +
                    "Have you reviewed/printed the report and want to proceed?",
                    "Start New Year", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            // 5) الحذف
            try
            {
                clsCheck.ResetCheckHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reset failed. Data is unchanged.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("New year started ✅", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // أعد تحميل جدول المجموعات في هذا الفورم هنا (استدعِ ميثود التحميل الموجودة عندك)

        }
    }
}
