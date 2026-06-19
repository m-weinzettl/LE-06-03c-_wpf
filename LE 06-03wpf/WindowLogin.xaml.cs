using System;
using System.Windows;
using LE_06_03wpf.Model;

namespace LE_06_03wpf;

public partial class WindowLogin : Window
{
    public WindowLogin()
    {
        InitializeComponent();
    }

    public void BtnLogin_Click(object sender, RoutedEventArgs e)
    {
        string username = TxtUserName.Text.Trim();
        string password = TxtPassword.Text.Trim();

        try
        {
            if (username == AdminLogin.username && password == AdminLogin.password)
            {
                MessageBox.Show("Login erfolgreich", "Erfolg", MessageBoxButton.OK,
                    MessageBoxImage.Information);
                
                MainWindow mainWin = new MainWindow();
                mainWin.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Benutzername oder Passwort falsch.", "Fehler",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ein Fehler ist aufgetreten: {ex.Message}", "Fehler",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}