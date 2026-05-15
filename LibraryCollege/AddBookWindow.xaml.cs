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
    /// <summary>
    /// Логика взаимодействия для AddBookWindow.xaml
    /// </summary>
    public partial class AddBookWindow : Window
    {
        private readonly bulet1Entities _context;

        public AddBookWindow()
        {
            InitializeComponent();
            _context = new bulet1Entities();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string author = AuthorBox.Text;
            string name = NameBox.Text;
            string date= DateBox.Text;
            string izdatel = IzdatelBox.Text;

            var newBook = new Book()
            {
                name = name,
                author = author,
                izdadel = izdatel,
                date_izd = Convert.ToDateTime(date),
            };
            _context.Book.Add(newBook);
            _context.SaveChanges();

            MainWindow mainWindow = new MainWindow();  
            mainWindow.Show();
            this.Close();
        }
    }
}
