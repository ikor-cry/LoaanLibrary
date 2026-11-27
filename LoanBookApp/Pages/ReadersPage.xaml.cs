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
    /// Логика взаимодействия для ReadersPage.xaml
    /// </summary>
    public partial class ReadersPage : Page
    {
        List<Reader> list = new List<Reader>();
        public ReadersPage()
        {
            InitializeComponent();

            Get();

        }

        public async Task Get()
        {
            var cl = new HttpClient();
            list = await cl.GetFromJsonAsync<List<Reader>>("http://localhost:5213/api/reader");
            ReaderTable.ItemsSource = list;
        }
    }
}
