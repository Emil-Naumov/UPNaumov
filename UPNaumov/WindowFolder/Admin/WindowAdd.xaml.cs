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

namespace UPNaumov.WindowFolder.Admin
{
    /// <summary>
    /// Логика взаимодействия для WindowAddStaff.xaml
    /// </summary>
    public partial class WindowAdd : Window
    {
        SqlConnection sqlConnection =
          new SqlConnection(App.ConnectionString());
        SqlCommand sqlCommand;
        public WindowAdd()
        {
            InitializeComponent();
        }

        private void BAdd_Click(object sender, RoutedEventArgs e)
        {
                if (string.IsNullOrEmpty(tbSurname.Text))
                {
                    ClassFolder.ClassMB.MBError("Введите фамилию");
                    tbSurname.Focus();
                }
                else if (string.IsNullOrEmpty(tbName.Text))
                {
                    ClassFolder.ClassMB.MBError("Введите имя");
                    tbName.Focus();
                }
                else if (string.IsNullOrEmpty(tbPhoneNumber.Text))
                {
                    ClassFolder.ClassMB.MBError("Введите номер телефона");
                    tbPhoneNumber.Focus();
                }
                else if (string.IsNullOrEmpty(tbEmail.Text))
                {
                    ClassFolder.ClassMB.MBError("Введите почту");
                    tbEmail.Focus();
                }
                else if (string.IsNullOrEmpty(tbPost.Text))
                {
                    ClassFolder.ClassMB.MBError("Введите номер должности");
                    tbPost.Focus();
                }
                else
                {
                    try
                    {
                        sqlConnection.Open();
                        sqlCommand = new SqlCommand("INSERT INTO " +
                            "dbo.Staff (SurnameStaff,NameStaff," +
                            "PatronymicStaff,PhoneNumberStaff,EmailStaff," +
                            "IdPost) " +
                            "VALUES(@SurnameStaff,@NameStaff," +
                            "@PatronymicStaff,@PhoneNumberStaff," +
                            "@EmailStaff,@IdPost)", sqlConnection);
                        sqlCommand.Parameters.AddWithValue("SurnameStaff", tbSurname.Text);
                        sqlCommand.Parameters.AddWithValue("NameStaff", tbName.Text);
                        sqlCommand.Parameters.AddWithValue("PatronymicStaff", tbPatronymic.Text);
                        sqlCommand.Parameters.AddWithValue("PhoneNumberStaff", tbPhoneNumber.Text);
                        sqlCommand.Parameters.AddWithValue("EmailStaff", tbEmail.Text);
                        sqlCommand.Parameters.AddWithValue("IdPost", tbPost.Text);

                        sqlCommand.ExecuteNonQuery();
                        ClassFolder.ClassMB.MBInformation(
                            $"Сотрудник {tbSurname.Text} " +
                            $"{tbName.Text} " + $"{tbPatronymic.Text}" +
                            "успешно добавлен");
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
}
