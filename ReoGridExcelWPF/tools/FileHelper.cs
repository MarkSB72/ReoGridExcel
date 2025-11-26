using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReoGridExcelWPF.tools
{
    public static class FileHelper
    {
        public static string OpenFileDialog()
        {
            string filePath = null;
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.FileName = "Excel"; // Default file name
            dialog.DefaultExt = ".xlsx"; // Default file extension
            dialog.Filter = "Excel (.xlsx)|*.xlsx"; // Filter files by extension

            // Show open file dialog box
            bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            if (result == true)
            {
                // Open document
                filePath = dialog.FileName;
            }
            return filePath;
        }

        public static string SaveFileDialog()
        {
            string filePath = null;
            var dialog = new Microsoft.Win32.SaveFileDialog();
            dialog.FileName = "Excel"; // Default file name
            dialog.DefaultExt = ".xlsx"; // Default file extension
            dialog.Filter = "Excel (.xlsx)|*.xlsx"; // Filter files by extension

            // Show open file dialog box
            bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            if (result == true)
            {
                // Open document
                filePath = dialog.FileName;
            }
            return filePath;
        }
    }
}
