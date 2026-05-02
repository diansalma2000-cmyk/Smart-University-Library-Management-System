using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {


            // 1. إنشاء كائن أدمن جديد
            Admin admin = new Admin();

            // 2. أخذ البيانات من التكست بوكس (أي إيميل هيكتبه)
            string emailInput = txtAdminEmail.Text;
            string passInput = txtAdminPass.Text;

            // 3. التحقق
            if (admin.Authenticate(emailInput, passInput))
            {
                // تخزين الإيميل في الكائن عشان نستخدمه بعدين
                admin.Email = emailInput;

                MessageBox.Show("Welcome, " + admin.Email); // هيعرض إيميله الشخصي في الترحيب

                groupAdminLogin.Visible = false;
                groupAdminContro1.Visible = true;
                groupAdminContro1.BringToFront();
            }
            else
            {
                MessageBox.Show("Invalid Email format or Wrong Password!");
            }

        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            // 1. التأكد إن الخانات مش فاضية (Validation)
            if (string.IsNullOrWhiteSpace(txtBookID.Text) ||
                string.IsNullOrWhiteSpace(txtBookTitle.Text) ||
                string.IsNullOrWhiteSpace(txtBookAuthor.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // السطر ده مهم جداً لأنه بيوقف الكود ومبيخليهوش يكمل للإضافة
            }

            // 2. محاولة تحويل الـ ID لرقم (عشان ما يضربش ايرور لو كتبنا حروف)
            int id;
            if (!int.TryParse(txtBookID.Text, out id))
            {
                MessageBox.Show("Please enter a numeric ID!", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. لو كله تمام.. ينفذ الإضافة
            string title = txtBookTitle.Text;
            string author = txtBookAuthor.Text;

            // بننادي على المود اللي في المانجر
            DataStore.LibManager.AddBook(id, title, author);

            // رسالة النجاح بتظهر "فقط" لو وصلنا للسطر ده
            MessageBox.Show("Book added successfully!");

            // مسح الخانات عشان نضيف كتاب جديد
            txtBookID.Clear();
            txtBookTitle.Clear();
            txtBookAuthor.Clear();

        }

        private void txtBookTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
    
    
}
