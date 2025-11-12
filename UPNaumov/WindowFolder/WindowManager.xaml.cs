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

namespace UPNaumov.WindowFolder
{
    /// <summary>
    /// Логика взаимодействия для WindowManager.xaml
    /// </summary>
    public partial class WindowManager : Window
    {
        public WindowManager()
        {
            InitializeComponent();
        }

        private void BChange_Click(object sender, RoutedEventArgs e)
        {
            WindowChange windowChange = new WindowChange();
            windowChange.ShowDialog();
        }

        private void BAdd_Click(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd();
            windowAdd.ShowDialog();
        }

        private void BList_Click(object sender, RoutedEventArgs e)
        {
            WindowListA windowListA = new WindowListA();
            windowListA.ShowDialog();
        }

        private void BBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
