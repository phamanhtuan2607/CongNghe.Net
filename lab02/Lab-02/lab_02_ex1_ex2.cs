using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace lab_02_ex1_ex2
{
    public interface IBook
    {
        string this[int index] { get; set; }
        string Title { get; set; }
        string Author { get; set; }
        string Publisher { get; set; }
        string ISBN { get; set; }
        int Year { get; set; }
        void Show();
    }

    public class Book : IBook
    {
        private string title;
        private string author;
        private string publisher;
        private int year;
        private string isbn;
        private ArrayList chapter = new ArrayList();
        public string this[int index]
        {
            get
            {
                if (index >= 0 && index < chapter.Count)
                {
                    return (string)chapter[index];
                }
                else
                {
                    throw new IndexOutOfRangeException();
                }
            }
            set
            {
                if (index >= 0 && index < chapter.Count)
                {
                    chapter[index] = value;
                }
                else if (index == chapter.Count)
                {
                    chapter.Add(value);
                }
                else
                {
                    throw new IndexOutOfRangeException();
                }
            }
        }
        public string Title { get => title; set => title = value; }
        public string Author { get => author; set => author = value; }
        public string Publisher { get => publisher; set => publisher = value; }
        public string ISBN { get => isbn; set => isbn = value; }
        public int Year { get => year; set => year = value; }
        public Book()
        {
            isbn = "";
            title = "";
            author = "";
            publisher = "";
            year = 0;
            chapter = new ArrayList();
        }
        public Book(string isbn, string title, string author, string publisher, int year)
        {
            this.isbn = isbn;
            this.title = title;
            this.author = author;
            this.publisher = publisher;
            this.year = year;
            chapter = new ArrayList();
        }
        public void Show()
        {
          Console.WriteLine("==================================");
          Console.WriteLine("Title: " + title);
          Console.WriteLine("Author: " + author);
          Console.WriteLine("Publisher: " + publisher);
          Console.WriteLine("Year: " + year);
          Console.WriteLine("ISBN: " + isbn);
          Console.WriteLine("Chapter:");
            for (int i = 0; i < chapter.Count; i++)
            {
                Console.WriteLine("\t{0} : {1}", i + 1, chapter[i]);
            }
          Console.WriteLine("==================================");
        }
        public void Input()
        {
            Console.Write("Enter ISBN: ");
            isbn = Console.ReadLine();
            Console.Write("Enter Title: ");
            title = Console.ReadLine();
            Console.Write("Enter Author: ");
            author = Console.ReadLine();
            Console.Write("Enter Publisher: ");
            publisher = Console.ReadLine();
            Console.Write("Enter Year: ");
            year = int.Parse(Console.ReadLine());

            Console.WriteLine("Input chapter (finished with empty string):");
            string str;
            do
            {
                str = Console.ReadLine();
                if (str.Length > 0)
                    chapter.Add(str);
            } while (str.Length > 0);
        }
    }
    public class BookCompareByAuthor : IComparer
    {
        public int Compare(object x, object y)
        {
            Book book1 = (Book)x;
            Book book2 = (Book)y;
            return string.Compare(book1.Author, book2.Author);
        }
    }
    public class BookCompareByYear : IComparer
    {
        public int Compare(object x, object y)
        {
            Book book1 = (Book)x;
            Book book2 = (Book)y;
            return book1.Year - book2.Year;
        }
    }
    public class BookCompareByTitle : IComparer
    {
        public int Compare(object x, object y)
        {
            Book book1 = (Book)x;
            Book book2 = (Book)y;
            return string.Compare(book1.Title, book2.Title);
        }
    }

    public class BookList
    {
        private ArrayList list = new ArrayList();
        public void AddBook()
        {
            Book b = new Book();
            b.Input();
            list.Add(b);
        }
        public void InputList()
        {
            int n;
            Console.Write("Amount of books: ");
            n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                AddBook();
            }
        }
        public void ShowList()
        {
            foreach (Book b in list)
            {
                b.Show();
            }
        }
        public void SortByAuthor()
        {
            list.Sort(new BookCompareByAuthor());
        }
        public void SortByYear()
        {
            list.Sort(new BookCompareByYear());
        }
        public void SortByTitle()
        {
            list.Sort(new BookCompareByTitle());
        }
    }
   /* class Program
    {
        static void Main(string[] args)
        {
            BookList bookList = new BookList();
            bookList.InputList();

            // Xuất danh sách ban đầu
            Console.WriteLine("\n========== ORIGINAL LIST ==========");
            bookList.ShowList();

            // Sắp xếp theo tác giả
            bookList.SortByAuthor();
            Console.WriteLine("\n========== SORTED BY AUTHOR ==========");
            bookList.ShowList();

            // Sắp xếp theo năm xuất bản
            bookList.SortByYear();
            Console.WriteLine("\n========== SORTED BY YEAR ==========");
            bookList.ShowList();
            // Sắp xếp theo tiêu đề
            bookList.SortByTitle();
            Console.WriteLine("\n========== SORTED BY TITLE ==========");
            bookList.ShowList();

            Console.ReadLine();
        }
    } */
}
