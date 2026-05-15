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

    public partial class GiveBookWindow : Window
    {
        private readonly bulet1Entities _context;
        private int currentbookid;
        public GiveBookWindow(int bookid)
        {
            InitializeComponent();
            _context = new bulet1Entities();
            currentbookid = bookid;
            LoadUser();
        }
        public void LoadUser()
        {
            var book = _context.User.ToList();

            ListBook.ItemsSource = book;
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            var selcectuser = ListBook.SelectedItem as User;

            var newgivebook = new GiveBook
            {
                bookid = currentbookid,
                userid = selcectuser.userid,
                date_give = DateTime.UtcNow

            };

            _context.GiveBook.Add(newgivebook);
            _context.SaveChanges();
            this.Close();
        }
    }
}
