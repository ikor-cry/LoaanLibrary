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
using LoanLibraryApi;

namespace LoanBookApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoanPage.xaml
    /// </summary>
    public partial class LoanPage : Page
    {
     

        public LoanPage()
        {
            InitializeComponent();

            LoanGet();
            CBXFilterFill(CBXFilter);


        }

        async private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddLoansWindow w = new AddLoansWindow();
            Loans l = new Loans();
            w.DataContext = l;
            if(w.ShowDialog() == true)
            {
                await AddLoan(l);
                
            }
            await LoanGet();
            
        }

        async private void DelButton_Click(object sender, RoutedEventArgs e)
        {
            if (LoanTable.SelectedItem is Loans p)
            {
                await Delete(p.LoansId);
                await LoanGet();
            }
            
        }

        async private void EdiButton_Click(object sender, RoutedEventArgs e)
        {
            EditLoanWindow w = new EditLoanWindow();
            if (LoanTable.SelectedItem is Loans p)
            {
                w.DataContext = p;

                if(w.ShowDialog() == true)
                {
                  
                    await EditLoan(p);
                 
                        await LoanGet();
                }
            }
                
            
        }

        async private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            await GetSearch(TXTSearch);
            
        }

        private void CBXFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CBXFilter.SelectedItem is Books b)
            {
                if (b != null)
                {
                    GetFiter(b);
                }
            }

        }
        public async Task LoanGet()
        {
            var cl = new HttpClient();
            var l = await cl.GetFromJsonAsync<ApiResponse<List<Loans>>>("http://localhost:5213/api/loans");
            //LoanTable.ItemsSource = null;
            LoanTable.ItemsSource = l.Data;
        }
        public async Task Delete(int id)
        {
            var cl = new HttpClient();
            var l = await cl.DeleteFromJsonAsync<List<Loans>>($"http://localhost:5213/api/loans/{id}");
        }
        public async Task AddLoan(Loans l)
        {
            var cl = new HttpClient();
            await cl.PostAsJsonAsync("http://localhost:5213/api/loans", l);
        }
        public async Task EditLoan(Loans l)
        {
            l.Book = null;
            l.Reader = null;

            var cl = new HttpClient();
            await cl.PutAsJsonAsync("http://localhost:5213/api/loans", l);
        }
        public async Task GetSearch(TextBox q)
        {
            var cl = new HttpClient();
            var l = await cl.GetFromJsonAsync<ApiResponse<List<Loans>>>($"http://localhost:5213/api/loans?b={q.Text}");
            LoanTable.ItemsSource = l.Data;
        }
        public async Task GetFiter(Books b)
        {
            var cl = new HttpClient();
            var l = await cl.GetFromJsonAsync<ApiResponse<List<Loans>>>($"http://localhost:5213/api/loans?b={b.Title}");
            LoanTable.ItemsSource = l.Data;
        }
        public async Task CBXFilterFill(ComboBox cbx)
        {
            var cl = new HttpClient();
            var l = await cl.GetFromJsonAsync<ApiResponse<List<Books>>>("http://localhost:5213/api/loans/Books");
            cbx.ItemsSource = l.Data;
        }
    }
}
