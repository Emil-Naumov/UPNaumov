using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace UPNaumov.WindowFolder.Admin
{
    /// <summary>
    /// Логика взаимодействия для WindowAdmin.xaml
    /// </summary>
    public partial class WindowAdmin : Window
    {
        public WindowAdmin()
        {
            InitializeComponent();
        }
        private void btnListStaff_Click(object sender, RoutedEventArgs e)
        {
            WindowList windowList = new WindowList();
            windowList.ShowDialog();
        }

        private void btnAddStaff_Click(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd();
            windowAdd.ShowDialog();
        }

        private void btnChangeStaff_Click(object sender, RoutedEventArgs e)
        {
            WindowChange windowChangeStaff = new WindowChange();
            windowChangeStaff.ShowDialog();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            ClassFolder.ClassMB.ExitMB();
        }
    }
}
