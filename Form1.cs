using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbFilter.Items.Add("همه");// ایمجا کومبوباکس پر میکنیم البته باید کلید جستجو بزنیم تا کار کنه
            cmbFilter.Items.Add("رشته کامپیوتر");
            cmbFilter.Items.Add("رشته ریاضی");
            cmbFilter.Items.Add("شهر تهران");
            cmbFilter.Items.Add("شهر شیراز");
            cmbFilter.Items.Add("شهر اصفهان");
            cmbFilter.SelectedIndex = 0;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            
            //وصل
            string connectionString = "Data Source=.;Initial Catalog=StudentManagementDB;Integrated Security=True;TrustServerCertificate=True";
            string query = @"
                SELECT 
                    s.StudentID AS 'شماره دانشجویی',
                    s.FirstName + ' ' + s.LastName AS 'نام و نام خانوادگی',
                    s.Field AS 'رشته تحصیلی',
                    s.EntryYear AS 'سال ورود',
                    s.City AS 'شهر',
                    s.Status AS 'وضعیت'
                FROM Students s
                ORDER BY s.StudentID";

            try
            {  //using یعنی بعد از تنظیمات خودکار اتصال ببیند حتی اگه خطا بیاد
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    // ی جدول مجازی 
                    DataTable dt = new DataTable();// همون conn که رفت دیتا اورد ، ریختش توی adaptpr با کمکش پر کنه جدول dt رو البته این ادبتوره نقش پرکردن داره 
                    adapter.Fill(dt);
                    dgvStudents.DataSource = dt;

                    MessageBox.Show("دانشجوها با موفقیت بارگذاری شدند!", "موفقیت",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }// هر نوع خطایی رو بریز تو ex
            catch (Exception ex)
            {
                MessageBox.Show("خطا در اتصال به دیتابیس: " + ex.Message, "خطا",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                // متن خطایی که تو ex هست رو با ex.message به دست میاریم 
            }
        }

        private void lbl_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=.;Initial Catalog=StudentManagementDB;Integrated Security=True;TrustServerCertificate=True";

            string query = @"
        SELECT 
            s.Field AS 'رشته تحصیلی',
            COUNT(s.StudentID) AS 'تعداد دانشجو',
            AVG(e.Grade) AS 'میانگین نمرات',
            MAX(e.Grade) AS 'بالاترین نمره',
            MIN(e.Grade) AS 'پایین‌ترین نمره',
            SUM(e.Grade) AS 'مجموع نمرات'
        FROM Students s
        LEFT JOIN Enrollments e ON s.StudentID = e.StudentID
        GROUP BY s.Field
        HAVING COUNT(s.StudentID) > 0
        ORDER BY AVG(e.Grade) DESC";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvStudents.DataSource = dt;

                    int totalStudents = 0;//برای شمارش تعداد دانشجو
                    foreach (DataRow row in dt.Rows)  // datarow میره تو datatable و سطر ها رو میگرده 
                    {
                        totalStudents += Convert.ToInt32(row["تعداد دانشجو"]);
                        // برو به سطر تعداد دانشجو که object هست و تبدیلش کن به عدد صحیح و اضافه اش کن به totalstident
                        // اگه مطمئنی که عدد هست:
                        // int count = (int)row["تعداد دانشجو"];
                        //totalStudents += count;
                    }

                    MessageBox.Show($"تعداد کل دانشجوها: {totalStudents}\n" +
                             $"تعداد رشته‌ها: {dt.Rows.Count}", "گزارش");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message);
            }
        }
///
        private void btnAdd_Click(object sender, EventArgs e)
        {

            Form addForm = new Form(); //یه فرم جدید در کنار خود صفحه ساخته میشه
            addForm.Text = "افزودن دانشجو جدید";
            addForm.Size = new Size(300, 400);// خود فرم و چیز هایی که قراره داشته باشه

            //location موقعیت اون میشه point(x,y) برای هرlable ما 10 تا حساب میکنیم و برای  text box 140 تا
            //محاسبه اش اینجوری میشه 10 (فاصله) + 120 (عرض Label) + 10 (فاصله) = 140
            Label lblID = new Label() { Text = "شماره دانشجویی:", Location = new Point(10, 20), Size = new Size(120, 20) };
            TextBox txtID = new TextBox() { Location = new Point(140, 20), Size = new Size(120, 20) };

            Label lblFirstName = new Label() { Text = "نام:", Location = new Point(10, 50), Size = new Size(120, 20) };
            TextBox txtFirstName = new TextBox() { Location = new Point(140, 50), Size = new Size(120, 20) };

            Label lblLastName = new Label() { Text = "نام‌خانوادگی:", Location = new Point(10, 80), Size = new Size(120, 20) };
            TextBox txtLastName = new TextBox() { Location = new Point(140, 80), Size = new Size(120, 20) };

            Label lblField = new Label() { Text = "رشته:", Location = new Point(10, 110), Size = new Size(120, 20) };
            TextBox txtField = new TextBox() { Location = new Point(140, 110), Size = new Size(120, 20) };

            Label lblYear = new Label() { Text = "سال ورود:", Location = new Point(10, 140), Size = new Size(120, 20) };
            TextBox txtYear = new TextBox() { Location = new Point(140, 140), Size = new Size(120, 20) };

            Label lblCity = new Label() { Text = "شهر:", Location = new Point(10, 170), Size = new Size(120, 20) };
            TextBox txtCity = new TextBox() { Location = new Point(140, 170), Size = new Size(120, 20) };

            Label lblStatus = new Label() { Text = "وضعیت:", Location = new Point(10, 200), Size = new Size(120, 20) };
            ComboBox cmbStatus = new ComboBox() { Location = new Point(140, 200), Size = new Size(120, 20) };
            cmbStatus.Items.AddRange(new object[] { "Active", "Graduated" });
            cmbStatus.SelectedIndex = 0;//پیش فرضش فعال هست اگه میخواین هیچی نباشه -1 بزارین

            Button btnSave = new Button() { Text = "ذخیره", Location = new Point(100, 240), Size = new Size(100, 30) };

          
            addForm.Controls.AddRange(new Control[] { lblID, txtID, lblFirstName, txtFirstName, lblLastName, txtLastName,
                                              lblField, txtField, lblYear, txtYear, lblCity, txtCity,
                                              lblStatus, cmbStatus, btnSave });

          
            btnSave.Click += (sender2, e2) =>// یه رویداد  به تابع اضافه میکنه روش قدیمش این بودهbtnSave.Click += new EventHandler(btnSave_Click); private void btnSave_Click(object sender, EventArgs e){ کد های اجرایی انجا میزاریم}
            //sender2 شی که رویداد رو ارسال کرده . e2 میشه جزییات که هرچی میتونه باشه  و اسم هرچی میتونیم بزاریم
            {
                string connectionString = "Data Source=.;Initial Catalog=StudentManagementDB;Integrated Security=True;TrustServerCertificate=True";

                string insertQuery = @"
            INSERT INTO Students (StudentID, FirstName, LastName, Field, EntryYear, City, Status)
            VALUES (@StudentID, @FirstName, @LastName, @Field, @EntryYear, @City, @Status)";// میشه ارسال داده ها

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand(insertQuery, conn);//دسنور هایی که باید بفرستی 
                        cmd.Parameters.AddWithValue("@StudentID", int.Parse(txtID.Text));
                        cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                        cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                        cmd.Parameters.AddWithValue("@Field", txtField.Text);
                        cmd.Parameters.AddWithValue("@EntryYear", int.Parse(txtYear.Text));
                        cmd.Parameters.AddWithValue("@City", txtCity.Text);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);
                        //استفاده از این قبل اسم متغیری که تو جودل هاست یعنی ی متغیر تو کوئری که قراره جایگزین بشه 
                        //Parameters=پارامتر های کوئری میشه ExecuteNonQuery() = دستوری رو اجرا کن که هیچ داده‌ای برنمیگردونه

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("دانشجو با موفقیت اضافه شد!");
                        addForm.Close();
                        btnLoad.PerformClick(); //برروزرسانی لیست
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطا: " + ex.Message);
                }
            };

            addForm.ShowDialog();//فرم افزودن باز میشه و تا بسته شدنش کاربر نمیتونه با فرم قبلی کار کنه
        }
////////////
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("لطفاً یک دانشجو را انتخاب کنید!");
                return;
            }

            int studentID = Convert.ToInt32(dgvStudents.CurrentRow.Cells["شماره دانشجویی"].Value);
            string firstName = dgvStudents.CurrentRow.Cells["نام و نام خانوادگی"].Value.ToString().Split(' ')[0];
            string lastName = dgvStudents.CurrentRow.Cells["نام و نام خانوادگی"].Value.ToString().Split(' ')[1];
            string field = dgvStudents.CurrentRow.Cells["رشته تحصیلی"].Value.ToString();
            int entryYear = Convert.ToInt32(dgvStudents.CurrentRow.Cells["سال ورود"].Value);
            string city = dgvStudents.CurrentRow.Cells["شهر"].Value.ToString();
            string status = dgvStudents.CurrentRow.Cells["وضعیت"].Value.ToString();

            Form editForm = new Form();
            editForm.Text = "ویرایش دانشجو";
            editForm.Size = new Size(300, 400);

            Label lblID = new Label() { Text = "شماره دانشجویی:", Location = new Point(10, 20), Size = new Size(120, 20) };
            TextBox txtID = new TextBox() { Text = studentID.ToString(), Location = new Point(140, 20), Size = new Size(120, 20), Enabled = false };

            Label lblFirstName = new Label() { Text = "نام:", Location = new Point(10, 50), Size = new Size(120, 20) };
            TextBox txtFirstName = new TextBox() { Text = firstName, Location = new Point(140, 50), Size = new Size(120, 20) };

            Label lblLastName = new Label() { Text = "نام‌خانوادگی:", Location = new Point(10, 80), Size = new Size(120, 20) };
            TextBox txtLastName = new TextBox() { Text = lastName, Location = new Point(140, 80), Size = new Size(120, 20) };

            Label lblField = new Label() { Text = "رشته:", Location = new Point(10, 110), Size = new Size(120, 20) };
            TextBox txtField = new TextBox() { Text = field, Location = new Point(140, 110), Size = new Size(120, 20) };

            Label lblYear = new Label() { Text = "سال ورود:", Location = new Point(10, 140), Size = new Size(120, 20) };
            TextBox txtYear = new TextBox() { Text = entryYear.ToString(), Location = new Point(140, 140), Size = new Size(120, 20) };

            Label lblCity = new Label() { Text = "شهر:", Location = new Point(10, 170), Size = new Size(120, 20) };
            TextBox txtCity = new TextBox() { Text = city, Location = new Point(140, 170), Size = new Size(120, 20) };

            Label lblStatus = new Label() { Text = "وضعیت:", Location = new Point(10, 200), Size = new Size(120, 20) };
            ComboBox cmbStatus = new ComboBox() { Location = new Point(140, 200), Size = new Size(120, 20) };
            cmbStatus.Items.AddRange(new object[] { "Active", "Graduated" });
            cmbStatus.Text = status;

            Button btnUpdate = new Button() { Text = "به‌روزرسانی", Location = new Point(100, 240), Size = new Size(100, 30) };

            editForm.Controls.AddRange(new Control[] { lblID, txtID, lblFirstName, txtFirstName, lblLastName, txtLastName,
                                               lblField, txtField, lblYear, txtYear, lblCity, txtCity,
                                               lblStatus, cmbStatus, btnUpdate });

            btnUpdate.Click += (sender2, e2) =>
            {
                string connectionString = "Data Source=.;Initial Catalog=StudentManagementDB;Integrated Security=True;TrustServerCertificate=True";

                string updateQuery = @"
            UPDATE Students 
            SET FirstName = @FirstName, 
                LastName = @LastName, 
                Field = @Field,
                EntryYear = @EntryYear,
                City = @City,
                Status = @Status
            WHERE StudentID = @StudentID";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand(updateQuery, conn);
                        cmd.Parameters.AddWithValue("@StudentID", studentID);
                        cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                        cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                        cmd.Parameters.AddWithValue("@Field", txtField.Text);
                        cmd.Parameters.AddWithValue("@EntryYear", int.Parse(txtYear.Text));
                        cmd.Parameters.AddWithValue("@City", txtCity.Text);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("دانشجو با موفقیت ویرایش شد!");
                        editForm.Close();
                        btnLoad.PerformClick();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطا: " + ex.Message);
                }
            };

            editForm.ShowDialog();
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
        
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("لطفاً یک دانشجو را انتخاب کنید!");
                return;
            }

            int studentID = Convert.ToInt32(dgvStudents.CurrentRow.Cells["شماره دانشجویی"].Value);

            DialogResult result = MessageBox.Show($"آیا از حذف دانشجو با شماره {studentID} مطمئن هستید؟",
                                                  "تأیید حذف",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);//DialogResult  نتیجه گفت و گو یا تعامل کاربر با پنجره ، پیام به کاربر نشان میده و نتیجه تو rusltمیزاره

            if (result == DialogResult.Yes)
            {
                string connectionString = "Data Source=.;Initial Catalog=StudentManagementDB;Integrated Security=True;TrustServerCertificate=True";

                string deleteQuery = @"
            BEGIN TRANSACTION
            DELETE FROM Enrollments WHERE StudentID = @StudentID
            DELETE FROM Students WHERE StudentID = @StudentID
            COMMIT TRANSACTION";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                        cmd.Parameters.AddWithValue("@StudentID", studentID);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("دانشجو با موفقیت حذف شد!");
                        btnLoad.PerformClick();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطا: " + ex.Message);
                }
            }
        
    }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            string searchText = txtSearch.Text.Trim();
            string filterType = cmbFilter.SelectedItem.ToString();

            string connectionString = "Data Source=.;Initial Catalog=StudentManagementDB;Integrated Security=True;TrustServerCertificate=True";
            string query = @"
        SELECT 
            s.StudentID AS 'شماره دانشجویی',
            s.FirstName + ' ' + s.LastName AS 'نام و نام خانوادگی',
            s.Field AS 'رشته تحصیلی',
            s.EntryYear AS 'سال ورود',
            s.City AS 'شهر',
            s.Status AS 'وضعیت'
        FROM Students s
        WHERE 1=1"; //برای راحت تر نوشتم شرط هایی که میخوان اضافه بشن یا نشن

            if (!string.IsNullOrEmpty(searchText))
            {
                query += $" AND (s.FirstName LIKE '%{searchText}%' OR s.LastName LIKE '%{searchText}%' OR s.StudentID LIKE '%{searchText}%')";
            }

            if (filterType == "رشته کامپیوتر")
                query += " AND s.Field = 'Computer'";
            else if (filterType == "رشته ریاضی")
                query += " AND s.Field = 'Math'";
            else if (filterType == "شهر تهران")
                query += " AND s.City = 'Tehran'";
            else if (filterType == "شهر شیراز")
                query += " AND s.City = 'Shiraz'";
            else if (filterType == "شهر اصفهان")
                query += " AND s.City = 'Isfahan'";

            query += " ORDER BY s.StudentID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvStudents.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message);
            }
        }
    }
}
