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
using System.Windows.Shapes;

namespace LibraryCollege
{

    public partial class EditBookWindow : Window
    {
        private readonly bulet1Entities _context;
        private int currentbookid;
        public EditBookWindow(int bookid)
        {
            InitializeComponent();
            _context = new bulet1Entities();
            currentbookid = bookid;
            LoadCurrentDataBook();
        }

        public void LoadCurrentDataBook()
        {
            var book = _context.Book.FirstOrDefault(b => b.bookid == currentbookid);
            AuthorBox.Text = book.author;
            NameBox.Text = book.name;
            IzdatelBox.Text = book.izdadel;
            DateBox.Text = book.date_izd.ToString();

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var book = _context.Book.FirstOrDefault(b => b.bookid == currentbookid);

            book.name = NameBox.Text;
            book.izdadel = IzdatelBox.Text;
            book.author = AuthorBox.Text;
            book.date_izd = Convert.ToDateTime(DateBox.Text);
                
       
            _context.SaveChanges();

            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
