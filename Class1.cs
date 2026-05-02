using System;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace WindowsFormsApp4
{
    // أنواع اليوزرز وحالة الكتاب
    public enum UserRole { Admin, Student }
    public enum BookStatus { Available, Borrowed }
    public enum StudyYear { FirstYear, SecondYear, ThirdYear, FourthYear }

    // 1. الكلاس الأب (Base User)
    public class User
    {
        public int ID { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public UserRole Role { get; set; }

        // دالة عرض البيانات الافتراضية
        public virtual string GetInfo()
        {
            return $"ID: ({ID}) | Name: ({Name}) | Role: ({Role})";
        }
    }

    // 2. كلاس الطالب (يرث من User)
    public class Student : User
    {
        public StudyYear Year { get; set; }
        public string Department { get; set; }


        public Student(int id, string email)
        {
            this.ID = id;
            this.Email = email;
            this.Role = UserRole.Student; // تحديد الرتبة كطالب تلقائياً
        }

        // 3. إعادة كتابة دالة عرض البيانات (Polymorphism)
        /*public override string GetInfo()
        {
            // عرض البيانات الأساسية من الأب (ID و Name) مع إضافة الإيميل الجامعي
            return base.GetInfo() + " | University Email: (" + Email + ")";
        }*/
        public override string GetInfo()
        {

            return "ID : ({ID}) | Email : ({Email)}";
        }

        // 4. دالة إضافية ل عرض رسالة نجاح مخصصة
        public string GetWelcomeMessage()
        {
            return "Student registered successfully with ID: " + ID;
        }

    }

    // 3. كلاس الأدمن (يرث من User)
    public class Admin : User
    {
        public Admin() { }

        public Admin(string name, string password)
        {
            this.Name = name;
            this.Password = password;
            this.Role = UserRole.Admin;
        }
        public bool Authenticate(string inputEmail, string inputPass)
        {
            if (inputEmail.Contains("@") && inputPass == "123")
            {
                return true;
            }
            return false;
        }

        // دالة التحقق من الدخول (Login Logic)

    }

    // 4. كلاس الكتاب
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public BookStatus Status { get; set; }

        public Book(int id, string title, string author)
        {
            this.BookID = id;
            this.Title = title;
            this.Author = author;
            this.Status = BookStatus.Available;
        }

        public string GetBookDetails()
        {
            return $"[{BookID}] {Title} - By: {Author} ({Status})";
        }
    }

    public class LibraryManager
    {
        public Book[] booksArray = new Book[100];
        public int bookCount = 0;

        // ده الـ Constructor (بيشتغل أول ما البرنامج يبدأ)
        public LibraryManager()
        {
            // إضافة كتب تجريبية في ListBox 
            AddBook(101, "C# Programming Guide", "Anders Hejlsberg");
            AddBook(102, "Introduction to OOP", "Dr. Ahmed");
            AddBook(103, "Data Structures", "Sara Mahmoud");
            AddBook(104, "Database Systems", "Raghu Ramakrishnan");
        }

        public void AddBook(int id, string title, string author)
        {
            if (bookCount < 100)
            {
                booksArray[bookCount] = new Book(id, title, author);
                bookCount++;
            }
        }

        // تأكدي إن دالة الحفظ موجودة عشان الأخطاء تروح
        public void SaveBooksToFile()
        {
            try
            {
                // فتح الملف أو إنشاؤه للكتابة
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter("books.txt"))
                {
                    for (int i = 0; i < bookCount; i++)
                    {
                        // كتابة بيانات الكتاب
                        sw.WriteLine(booksArray[i].BookID + "," + booksArray[i].Title + "," + booksArray[i].Author);
                    }
                }
            }
            catch (Exception ex)
            {
                // ده الجزء اللي كان ناقص.. لو حصل مشكلة في السيف يظهر رسالة
                System.Windows.Forms.MessageBox.Show("Error saving: " + ex.Message);
            }
        }
            



        
    }
        // 6. مخزن البيانات المشترك
        public static class DataStore
        {
            public static LibraryManager LibManager = new LibraryManager();
        }
    
}