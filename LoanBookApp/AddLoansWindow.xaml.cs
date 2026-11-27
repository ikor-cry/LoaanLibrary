using LoaanLibrary;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для AddLoansWindow.xaml
    /// </summary>
    public partial class AddLoansWindow : Window
    {
        LoanBookContext db = new LoanBookContext();

        public AddLoansWindow()
        {
            InitializeComponent();

            CBXBook.ItemsSource = db.Bookss.ToList();
            CBXReaderName.ItemsSource = db.Readers.ToList();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void DelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
