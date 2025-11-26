using ReoGridExcelWPF.tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ReoGridExcelWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            grid
        }


        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Close");
            Application.Current.Shutdown();
        }

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Normal)
                this.WindowState = WindowState.Maximized;
            else this.WindowState = WindowState.Normal;
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void PnlControlBar_MouseEnter(object sender, MouseEventArgs e)
        {
            this.MaxHeight = SystemParameters.MaximizedPrimaryScreenHeight;
        }

            

        private void PnlControlBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            WindowInteropHelper helper = new WindowInteropHelper(this);
            SendMessage(helper.Handle, 161, 2, 0);

        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            MenuItem item = (MenuItem)sender;
            string filePath = null;
            if (item.Header.ToString() == "Open")
            {
                filePath = FileHelper.OpenFileDialog();
                if(filePath != null)
                {
                    try
                    {
                        grid.Load(filePath, unvell.ReoGrid.IO.FileFormat.Excel2007);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
            else if (item.Header.ToString() == "Close")
            {
                grid.Reset();
            }
            else if (item.Header.ToString() == "Save")
            {
                if(filePath != null)
                {
                    grid.Save(filePath, unvell.ReoGrid.IO.FileFormat.Excel2007);
                }
                else
                {
                    filePath = FileHelper.SaveFileDialog();
                    if(filePath != null)
                    {
                        grid.Save(filePath, unvell.ReoGrid.IO.FileFormat.Excel2007);
                    }
                    else
                    {
                        // got some error
                    }
                }
            }
            else if(item.Header.ToString() == "Save As")
            {
                filePath = FileHelper.SaveFileDialog();
                if (filePath != null)
                {
                    grid.Save(filePath, unvell.ReoGrid.IO.FileFormat.Excel2007);
                }
                else
                {
                    // got some error
                }
            }
        }
    }
}
