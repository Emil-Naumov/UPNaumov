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
    /// Логика взаимодействия для WindowListUsers.xaml
    /// </summary>
    public partial class WindowChange : Window
    {
        ClassFolder.ClassDG classDG;
        public WindowChange()
        {
            InitializeComponent();
            classDG = new ClassFolder.ClassDG(DListUsers);
        }
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            classDG.LoadDB("Select * From dbo.View_1" +
                $"WHERE SurnameStaff LIKE '%{TBSearch.Text}%'" +
                $"OR NameStaff LIKE '%{TBSearch.Text}%' " +
                $"OR NamePost LIKE '%{TBSearch.Text}%' ");
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            classDG.LoadDB("SELECT * FROM dbo.View_1");
        }
        private void dgListUsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            App.Id = classDG.SelectId();
            WindowAdd windowAdd = new WindowAdd();
            windowAdd.Show();
            this.Close();
        }
    }
}
