using LibraryCollege.Context;
using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LibraryCollege
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly bulet1Entities _context;
        public MainWindow()
        {
            InitializeComponent();
            _context = new bulet1Entities();
            LoadBook();
            LoadAuthors();
        }


        public void LoadBook()
        {
            var book = _context.Book.ToList();

            ListBook.ItemsSource = book;
        }

        public void LoadAuthors()
        {
            var authors = _context.Book.Select(b => b.author).Distinct().ToList();
            CmbAuthor.Items.Clear();
            CmbAuthor.Items.Add("По умолчанию");
            foreach (var author in authors)
            {
                CmbAuthor.Items.Add(author);
            }
            CmbAuthor.SelectedIndex = 0;
        }
        public void AllSearchFilter()
        {
            if (SearchName == null || CmbAuthor == null)
            {
                LoadBook();
                return;
            }
            var filter = _context.Book.AsQueryable();
            if(CmbAuthor.SelectedIndex != 0 && CmbAuthor.SelectedItem != null)
            {
                string author = CmbAuthor.SelectedItem.ToString();

                filter = filter.Where(f => f.author == author);
          
            }
            if (SearchName.Text != null)
            {
               filter = filter.Where(f => f.name.Contains(SearchName.Text));
            }

            ListBook.ItemsSource = filter.ToList();
        }
        private void SearchBoxNameBook(object sender, TextChangedEventArgs e)
        {
            AllSearchFilter();
        }

        private void ComboBoxAuthor(object sender, SelectionChangedEventArgs e)
        {
            AllSearchFilter();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AddBookWindow addBookWindow = new AddBookWindow(); 
            addBookWindow.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var selectBook = ListBook.SelectedItem as Book;
            if (selectBook != null)
            {

                _context.Book.Remove(selectBook);
                _context.SaveChanges();
                MessageBox.Show("Успех удаления");
                LoadBook();
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var selectBook = ListBook.SelectedItem as Book;
            EditBookWindow editBookWindow = new EditBookWindow(selectBook.bookid);
            editBookWindow.Show();
            this.Close();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            UserBookWindow userBookWindow = new UserBookWindow();
            userBookWindow.Show();
            this.Close();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            var selectbook = ListBook.SelectedItem as Book;

            GiveBookWindow giveBookWindow = new GiveBookWindow(selectbook.bookid);
            giveBookWindow.Show();          

            
        }
    }
}
