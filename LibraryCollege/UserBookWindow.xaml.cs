using LibraryCollege.Context;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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

namespace LibraryCollege
{
    
    public partial class UserBookWindow : Window
    {
        private readonly bulet1Entities _context;
        public UserBookWindow()
        {
            InitializeComponent();
            _context = new bulet1Entities();
            LoadGiveBook();

        }

        public void LoadGiveBook()
        {
            var giveBook = _context.GiveBook.ToList();

            ListUserBook.ItemsSource = giveBook;
        }
        public void LoadData()
        {
            if (SearchNameBook == null || SearchFIO == null)
            {
                LoadGiveBook();
                return;
            }

            var givebookfilter = _context.GiveBook.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchNameBook.Text))
            {
                // Используем Where вместо FirstOrDefault
                var filterbookids = _context.Book
                    .Where(f => f.name.Contains(SearchNameBook.Text))
                    .Select(f => f.bookid)
                    .ToList();
                var filterfioids = _context.User.Where(f => f.fio.Contains(SearchFIO.Text)).Select(f => f.userid).ToList();
                if(filterfioids.Any())
                {
                    givebookfilter = givebookfilter.Where(g => filterfioids.Contains((int)g.userid));
                }
                // Проверяем, есть ли результаты
                if (filterbookids.Any())
                {
                    givebookfilter = givebookfilter.Where(g => filterbookids.Contains((int)g.bookid));
                }
                else
                {
                    ListUserBook.ItemsSource = new List<GiveBook>();
                    return;
                }
            }

            ListUserBook.ItemsSource = givebookfilter.ToList();
        }
        private void SearchBoxNameBook(object sender, TextChangedEventArgs e)
        {
            LoadData();
        }

        private void SearchBoxFIO(object sender, TextChangedEventArgs e)
        {
            LoadData();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
