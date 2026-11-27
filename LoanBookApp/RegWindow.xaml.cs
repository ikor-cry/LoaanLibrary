using LoaanLibrary;
using LoaanLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LoanBookApp
{
    /// <summary>
    /// Логика взаимодействия для RegWindow.xaml
    /// </summary>
    public partial class RegWindow : Window
    {
        LoanBookContext db = new LoanBookContext();
        public RegWindow()
        {
            InitializeComponent();


            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(TXTLog.Text) || string.IsNullOrWhiteSpace(TXTPassword.Text))
            {
                MessageBox.Show("Заполните строки корректно");
            }
            if(db.users.Any(s=>s.Login == TXTLog.Text && s.Password == TXTPassword.Text))
            {
                MainWindow w = new MainWindow();
                this.Close();
                w.Show();
            }
            else
            {
                MessageBox.Show("Неправильно введеный логин или пароль");
            }
        }
    }
}
