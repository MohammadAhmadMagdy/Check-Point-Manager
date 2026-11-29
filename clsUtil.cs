using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Check_Point_Manager
{
    public static class clsUtil
    {
        public static void BackupDatabaseWithAutoCleanAsync()
        {
           
            Task.Run(() =>
            {
                try
                {
                    string sourceFile = Path.Combine(Application.StartupPath, "Stock.db");
                    if (!File.Exists(sourceFile)) return;

                    string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    string targetFolder = Path.Combine(desktopPath, @"chp_db_Backup");

                    if (!Directory.Exists(targetFolder))
                    {
                        Directory.CreateDirectory(targetFolder);
                    }

                    string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                    string destFileName = $"Stock_Backup_{timestamp}.db";
                    string destinationFile = Path.Combine(targetFolder, destFileName);

                   
                    File.Copy(sourceFile, destinationFile, true);

              
                    DirectoryInfo directoryInfo = new DirectoryInfo(targetFolder);
                    FileInfo[] files = directoryInfo.GetFiles("Stock_Backup_*.db");
                    DateTime thresholdDate = DateTime.Now.AddDays(-3);

                    foreach (FileInfo file in files)
                    {
                        if (file.LastWriteTime < thresholdDate)
                        {
                            file.Delete();
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Backup Error: " + ex.Message);
                }
            });
        }
       
        public static bool BackupDatabaseNow(string Tag)
        {
            try
            {
                string sourceFile = Path.Combine(Application.StartupPath, "Stock.db");
                if (!File.Exists(sourceFile)) return false;

                string targetFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "chp_db_Backup");
                Directory.CreateDirectory(targetFolder);

                string destFile = Path.Combine(targetFolder,
                    $"Stock_{Tag}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.db");

                File.Copy(sourceFile, destFile, false);

                return File.Exists(destFile) && new FileInfo(destFile).Length > 0;
            }
            catch
            {
                return false;
            }
        }

        
        public static string ExportCheckHistoryReport(DataTable dtChecks, DataTable dtGroups)
        {
            string Folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "chp_db_Backup");
            Directory.CreateDirectory(Folder);

            string FilePath = Path.Combine(Folder,
                $"CheckHistory_Report_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xlsx");

            DataTable Groups = new DataView(dtGroups)
                .ToTable(false, "GroupNumber", "GroupName", "CheckCounter", "LastCheckDate");
            Groups.TableName = "GroupsSummary";
            Groups.Columns["CheckCounter"].ColumnName = "TotalChecks";

            DataTable Checks = new DataView(dtChecks)
                .ToTable(false, "GroupNumber", "GroupName", "CheckedDate", "CheckedByUserName");
            Checks.TableName = "AllChecks";

            using (var wb = new ClosedXML.Excel.XLWorkbook())
            {
                var wsGroups = wb.Worksheets.Add("Groups Summary");
                wsGroups.Cell(1, 1).InsertTable(Groups);

                object Sum = Groups.Compute("SUM(TotalChecks)", "");
                int TotalRow = Groups.Rows.Count + 3;
                wsGroups.Cell(TotalRow, 1).Value = "Total checks";
                wsGroups.Cell(TotalRow, 3).Value = Sum == DBNull.Value ? 0 : Convert.ToInt32(Sum);
                wsGroups.Row(TotalRow).Style.Font.Bold = true;
                wsGroups.Columns().AdjustToContents();

                var wsChecks = wb.Worksheets.Add("All Checks");
                wsChecks.Cell(1, 1).InsertTable(Checks);
                wsChecks.Columns().AdjustToContents();

                // Delete if Error :
                foreach (var ws in wb.Worksheets)
                {
                    ws.PageSetup.PageOrientation = ClosedXML.Excel.XLPageOrientation.Landscape;
                    ws.PageSetup.PagesWide = 1;
                }

                wb.SaveAs(FilePath);
            }

            return FilePath;
        }
    }
}
