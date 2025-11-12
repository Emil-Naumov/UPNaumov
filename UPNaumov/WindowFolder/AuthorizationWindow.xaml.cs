using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Media;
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
    /// Логика взаимодействия для AuthorizationWindow.xaml
    /// </summary>
    public partial class AuthorizationWindow : Window
    {
        SqlConnection sqlConnection = new 
        SqlConnection(App.ConnectionString());
        SqlCommand sqlCommand;
        SqlDataReader dataReader;
        public AuthorizationWindow()
        {
            InitializeComponent();
            var player = new MediaPlayer();
            player.Open(new Uri(@"D:\Программы\Naumov 03-1ISP\UPNaumov\UPNaumov\ikson.mp3", UriKind.RelativeOrAbsolute));
            player.Play();
        }
        private void BExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BEnter_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(tbLogin.Text))
            {
                ClassFolder.ClassMB.MBError("Введите логин");
                tbLogin.Focus();
            }
            else if (string.IsNullOrEmpty(psbPassword.Password))
            {
                ClassFolder.ClassMB.MBError("Введите пароль");
                tbLogin.Focus();
            }
            else
            {
                try
                {
                    sqlConnection.Open();
                    sqlCommand = new SqlCommand("Select * from dbo.[User]" +
                        $"Where LoginUser='{tbLogin.Text}'", sqlConnection);

                    dataReader = sqlCommand.ExecuteReader();
                    dataReader.Read();
                    if (dataReader[2].ToString() != psbPassword.Password)
                    {
                        ClassFolder.ClassMB.MBError("Не верный пароль");
                        psbPassword.Focus();
                    }
                    else
                    {
                        switch (dataReader[3].ToString())
                        {
                            case "1":
                                Admin.WindowAdmin windowAdmin =
                                  new Admin.WindowAdmin();
                                windowAdmin.ShowDialog();
                                break;

                            case "2":
                                WindowManager windowManager =
                                  new WindowManager();
                                windowManager.ShowDialog();
                                break;
                        }

                    }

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
