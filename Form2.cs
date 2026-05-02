using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{

    public partial class Form2 : Form
    {
        public Form2( )
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtStudentEmail.Text;
            string idText = txtStudentID.Text;

            // 1. الشرط الأول: التأكد أن الإيميل ينتهي بـ .eg
            bool isEmailValid = email.EndsWith(".eg");

            // 2. الشرط الثاني: التأكد أن الـ ID مكون من 10 أرقام بالضبط
            // نتحقق أن طول النص 10 وهل هو أرقام فقط
            bool isIDValid = (idText.Length == 10 && long.TryParse(idText, out _));

            // التحقق النهائي
            if (isEmailValid && isIDValid)
            {
                // إذا تحققت الشروط، ننشئ كائن الطالب ونكمل
                Student s = new Student(int.Parse(idText.Substring(0, 9)), email); // أخذنا جزء من الرقم كـ ID
                MessageBox.Show("Welcome! Your university , email and ID are valid.");
                groupStudentLogin.Visible = false;
                groupLibrary.Visible = true;

                // هنا تفتحي الشاشة اللي بعدها أو تظهري كتب الطالب
                // 3. نلف على المصفوفة ونعرض الكتب كتاب كتاب
                for (int i = 0; i < DataStore.LibManager.bookCount; i++)
                {
                    // بنجيب الكتاب من المصفوفة
                    var book = DataStore.LibManager.booksArray[i];

                    // بنعرض بياناته في السطر (رقم الكتاب - العنوان - المؤلف)
                    string bookInfo = $"[{book.BookID}]  {book.Title}  -  By: {book.Author}";

                    listBox1.Items.Add(bookInfo);
                }
            }
            else
            {
                // إظهار رسالة خطأ توضح المطلوب
                string errorMessage = "Validation Error:\n";

                if (!isEmailValid)
                    errorMessage += "- Email must end with '.eg'\n";

                if (!isIDValid)
                    errorMessage += "- ID must be exactly 10 digits\n";

                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

       
        private void LoadBooks()
        {
            listBox1.Items.Clear(); // نمسح القائمة القديمة
            for (int i = 0; i < DataStore.LibManager.bookCount; i++)
            {
                // بننادي دالة GetBookDetails اللي عملناها في كلاس الكتاب
                listBox1.Items.Add(DataStore.LibManager.booksArray[i].GetBookDetails());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
