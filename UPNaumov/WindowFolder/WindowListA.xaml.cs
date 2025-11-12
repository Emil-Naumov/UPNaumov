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
    /// Логика взаимодействия для WindowList.xaml
    /// </summary>
    public partial class WindowListA : Window
    {
        ClassFolder.ClassDG classDG;
        public WindowListA()
        {
            InitializeComponent();
            classDG = new ClassFolder.ClassDG(dgCustomer);

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            classDG.LoadDB("SELECT * FROM dbo.Customer");
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            classDG.LoadDB("Select * From dbo.Customer " +
                $"WHERE SurnameCustomer LIKE '%{TBSearch.Text}%' " +
                $"OR NameCustomer LIKE '%{TBSearch.Text}%' " +
                $"OR PatronymicCustomer LIKE '%{TBSearch.Text}%' ");
        }
    }
}
