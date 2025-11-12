using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
    /// Логика взаимодействия для WindowAdd.xaml
    /// </summary>
    public partial class WindowAdd : Window
    {
        SqlConnection sqlConnection =
          new SqlConnection(App.ConnectionString());
        SqlCommand sqlCommand;
        SqlDataReader dataReader;
        public WindowAdd()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand("SELECT * FROM dbo.Customer " +
                    $"WHERE [IdCustomer]='{App.Id}'", sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                dataReader.Read();
                tbSurname.Text = dataReader[1].ToString();
                tbName.Text = dataReader[2].ToString();
                tbPatronymic.Text = dataReader[3].ToString();
                tbPhoneNumber.Text = dataReader[4].ToString();
                tbEmail.Text = dataReader[5].ToString();
            }
            catch (Exception ex)
            {
                ClassFolder.ClassMB.MBError(ex);
            }
            finally
            {
                sqlConnection.Close();
            }

        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            WindowChange windowChangeCustomer = new WindowChange();
            windowChangeCustomer.Show();
            this.Close();
        }

        private void BSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand("UPDATE Customer " +
                    $"SET [SurnameCustomer]='{tbSurname.Text}'," +
                    $"[NameCustomer]='{tbName.Text}'," +
                    $"[PatronymicCustomer]='{tbPatronymic.Text}'," +
                    $"[PhoneNumberCustomer]='{tbPhoneNumber.Text}'," +
                    $"[EmailCustomer]='{tbEmail.Text}' " +
                    $"WHERE [IdCustomer]='{App.Id}'", sqlConnection);
                sqlCommand.ExecuteNonQuery();
                ClassFolder.ClassMB.MBInformation("Готово!");
            }
            catch (Exception ex)
            {
                ClassFolder.ClassMB.MBError(ex);
            }
            finally
            {
                sqlConnection.Close();
            }
        }
    }
}
