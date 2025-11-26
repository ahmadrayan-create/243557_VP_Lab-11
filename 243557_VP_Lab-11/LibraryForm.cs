using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore; 

namespace _243557_VP_Lab_11
{
    public partial class LibraryForm : Form
    {
        public LibraryForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            using (var context = new LibraryContext())
            {
                SeedData(context);
                RunLinqQueries(context);
            }
        }


        public void SeedData(LibraryContext context)
        {

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();


            context.Authors.AddRange(
                new Author { Name = "J.K. Rowling" },
                new Author { Name = "George Orwell" },
                new Author { Name = "Jane Austen" },
                new Author { Name = "Unpublished Writer" }
            );
            context.SaveChanges();


            context.Categories.AddRange(
                new Category { CategoryName = "Fantasy" },
                new Category { CategoryName = "Dystopian" },
                new Category { CategoryName = "Classic" }
            );
            context.SaveChanges();


            context.Books.AddRange(
                new Book { Title = "Harry Potter and the Sorcerer's Stone", AuthorId = 1, CategoryId = 1 },
                new Book { Title = "Harry Potter and the Chamber of Secrets", AuthorId = 1, CategoryId = 1 },
                new Book { Title = "1984", AuthorId = 2, CategoryId = 2 },
                new Book { Title = "Animal Farm", AuthorId = 2, CategoryId = 2 },
                new Book { Title = "Pride and Prejudice", AuthorId = 3, CategoryId = 3 }
            );

            context.SaveChanges();

            Console.WriteLine("Sample data inserted successfully.");

        }



        public void RunLinqQueries(LibraryContext context)
        {

            var query1 = from b in context.Books
                         join a in context.Authors on b.AuthorId equals a.AuthorId
                         select new { BookTitle = b.Title, AuthorName = a.Name };


            this.dgvBooksAuthors.DataSource = query1.ToList();



            var query2 = from b in context.Books
                         join c in context.Categories on b.CategoryId equals c.CategoryId
                         select new { BookTitle = b.Title, CategoryName = c.CategoryName };

            this.dgvBooksCategories.DataSource = query2.ToList();



            var query3 = from a in context.Authors
                         join b in context.Books on a.AuthorId equals b.AuthorId into bookGroup
                         select new { AuthorName = a.Name, BookCount = bookGroup.Count() };

            this.dgvAuthorCounts.DataSource = query3.ToList();



            var query4 = from a in context.Authors
                         join b in context.Books on a.AuthorId equals b.AuthorId into bookGroup
                         from bg in bookGroup.DefaultIfEmpty()
                         select new
                         {
                             AuthorName = a.Name,
                             BookName = bg.Title ?? "No Book"
                         };

            this.dgvLeftJoin.DataSource = query4.ToList();
        }

        private void dgvBooksCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void smartCartAppToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SmartMart SmartMart = new SmartMart();
            SmartMart.Show();
        }

        private void mainMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainForm MainForm = new MainForm();
            MainForm.Show();
        }
    }
}