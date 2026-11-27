using LoaanLibrary;
using LoaanLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LoanBookApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для BookPage.xaml
    /// </summary>
    public partial class BookPage : Page
    {
        List<Books> be = new List<Books>();

        public BookPage()
        {
            InitializeComponent();

            Print();

        }

        public async Task Print()
        {
            var Client = new HttpClient();
            be = await Client.GetFromJsonAsync<List<Books>>("http://localhost:5213/api/books"); 
            BookTable.ItemsSource = be;
        }
       
    }
}
