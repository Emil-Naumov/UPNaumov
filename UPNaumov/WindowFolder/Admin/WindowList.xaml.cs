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
    /// Логика взаимодействия для WindowListStaff.xaml
    /// </summary>
    public partial class WindowList : Window
    {
        ClassFolder.ClassDG classDG;
        public WindowList()
        {
            InitializeComponent();
            classDG = new ClassFolder.ClassDG(DListUsers);
        }
        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            classDG.LoadDB("Select * From dbo.ViewStaffPosts " +
            $"WHERE SurnameStaff LIKE '%{TBSearch.Text}%' " +
            $"OR NameStaff LIKE '%{TBSearch.Text}%' " +
           $"OR NamePost LIKE '%{TBSearch.Text}%' ");
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            classDG.LoadDB("SELECT * FROM dbo.ViewStaffPosts");
        }
    }
}
