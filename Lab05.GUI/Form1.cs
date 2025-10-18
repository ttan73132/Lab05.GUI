using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Lab05.BUS;
using Lab05.DAL.model;

namespace Lab05.GUI
{
    public partial class Form1 : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private List<Student> listStudents = new List<Student>();
        private List<Faculty> listFacultys = new List<Faculty>();

        private string avatarPath = "";
        private void EnsureDefaultMajors()
        {
            using (var db = new Model1())
            {
                foreach (var faculty in db.Faculties)
                {
                    // Kiểm tra nếu chưa có MajorID = 0 cho khoa
                    if (!db.Majors.Any(m => m.FacultyID == faculty.FacultyID && m.MajorID == 0))
                    {
                        db.Majors.Add(new Major
                        {
                            FacultyID = faculty.FacultyID,
                            MajorID = 0,
                            Name = "Chưa chọn"
                        });
                    }
                }
                db.SaveChanges();
            }
        }
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;

            button1.Click += Button1_Click; 
            button2.Click += Button2_Click; 
            checkBox1.CheckedChanged += CheckBox1_CheckedChanged;
            dataGridView1.CellClick += DataGridView1_CellClick;
            btnMoAnh.Click += BtnMoAnh_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
               
                SetGridViewStyle(dataGridView1);

                InitGridView();
                EnsureDefaultMajors();
                listFacultys = facultyService.GetAll();
                listStudents = studentService.GetAll();
                 
                FillFacultyCombobox(listFacultys);
                BindGrid(listStudents);
                

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillFacultyCombobox(List<Faculty> faculties)
        {
            faculties.Insert(0, new Faculty { FacultyID = 0, FacultyName = "-- Chọn Khoa --" });
            comboBox1.DataSource = faculties;
            comboBox1.DisplayMember = "FacultyName";
            comboBox1.ValueMember = "FacultyID";
        }
        private void InitGridView()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("StudentID", "MSSV");
            dataGridView1.Columns.Add("FullName", "Họ tên");
            dataGridView1.Columns.Add("FacultyName", "Khoa");
            dataGridView1.Columns.Add("AverageScore", "Điểm TB");
            dataGridView1.Columns.Add("MajorName", "Chuyên ngành");
        }
        private void BindGrid(List<Student> students)
        {
            dataGridView1.Rows.Clear();
            foreach (var s in students)
            {
                int idx = dataGridView1.Rows.Add();
                dataGridView1.Rows[idx].Cells[0].Value = s.StudentID;
                dataGridView1.Rows[idx].Cells[1].Value = s.FullName;
                dataGridView1.Rows[idx].Cells[2].Value = s.Faculty != null ? s.Faculty.FacultyName : "";
                dataGridView1.Rows[idx].Cells[3].Value = s.AverageScore.HasValue ? s.AverageScore.Value.ToString("0.00") : "";
                dataGridView1.Rows[idx].Cells[4].Value = s.Major != null ? s.Major.Name : "";
            }
        }

        private void SetGridViewStyle(DataGridView dgview)
        {
            dgview.BorderStyle = BorderStyle.None;
            dgview.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgview.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgview.BackgroundColor = Color.White;
            dgview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; 

            var row = dataGridView1.Rows[e.RowIndex];

            textBox1.Text = row.Cells[0].Value?.ToString();
            textBox2.Text = row.Cells[1].Value?.ToString();
            textBox3.Text = row.Cells[3].Value?.ToString();

            var facultyName = row.Cells[2].Value?.ToString();
            if (!string.IsNullOrEmpty(facultyName))
                comboBox1.SelectedValue = listFacultys.FirstOrDefault(f => f.FacultyName == facultyName)?.FacultyID;
            else
                comboBox1.SelectedIndex = 0;

            string studentID = row.Cells[0].Value?.ToString();
            var student = listStudents.FirstOrDefault(s => s.StudentID == studentID);

            if (student != null && !string.IsNullOrEmpty(student.Avatar) && File.Exists(student.Avatar))
            {
                avatarPath = student.Avatar;
                picAvatar.Image = Image.FromFile(student.Avatar);
            }
            else
            {
                avatarPath = "";
                picAvatar.Image = null;
            }
        }

        private void BtnMoAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string fileName = Path.GetFileName(ofd.FileName);
                    string imagesFolder = Path.Combine(Application.StartupPath, "Images");

                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    string destFile = Path.Combine(imagesFolder, fileName);

                    int count = 1;
                    string nameOnly = Path.GetFileNameWithoutExtension(fileName);
                    string ext = Path.GetExtension(fileName);
                    while (File.Exists(destFile))
                    {
                        destFile = Path.Combine(imagesFolder, $"{nameOnly}_{count}{ext}");
                        count++;
                    }

                    File.Copy(ofd.FileName, destFile);
                    avatarPath = destFile; 
                    picAvatar.Image = Image.FromFile(avatarPath);
                }
            }
        }

        private void Button1_Click(object sender, EventArgs e) 
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("MSSV không được để trống!");
                    return;
                }

                var student = new Student
                {
                    StudentID = textBox1.Text.Trim(),
                    FullName = textBox2.Text.Trim(),
                    AverageScore = string.IsNullOrEmpty(textBox3.Text) ? 0 : double.Parse(textBox3.Text),
                    FacultyID = (int)comboBox1.SelectedValue,
                    MajorID = 0, 
                    Avatar = avatarPath
                };

                studentService.Save(student);

                listStudents = studentService.GetAll();
                BindGrid(listStudents);
                MessageBox.Show("Lưu sinh viên thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void Button2_Click(object sender, EventArgs e) 
        {
            if (string.IsNullOrEmpty(textBox1.Text)) return;
            if (MessageBox.Show("Bạn có muốn xóa sinh viên này?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                studentService.Delete(textBox1.Text.Trim());
                listStudents = studentService.GetAll();
                BindGrid(listStudents);

                picAvatar.Image = null;
                avatarPath = "";
            }
        }

        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                var unassigned = studentService.GetUnassigned();
                BindGrid(unassigned);
            }
            else
            {
                listStudents = studentService.GetAll();
                BindGrid(listStudents);
            }
        }



        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("MSSV không được để trống!");
                    return;
                }

                var student = new Student
                {
                    StudentID = textBox1.Text.Trim(),
                    FullName = textBox2.Text.Trim(),
                    AverageScore = string.IsNullOrEmpty(textBox3.Text) ? 0 : double.Parse(textBox3.Text),
                    FacultyID = (int)comboBox1.SelectedValue,
                    MajorID = 0, 
                    Avatar = avatarPath 
                };

                studentService.Save(student); 

                listStudents = studentService.GetAll();
                BindGrid(listStudents);
                MessageBox.Show("Lưu sinh viên thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void chucNangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Tạo instance của Form2
            Form2 frm = new Form2();

            // Hiển thị Form2 dưới dạng cửa sổ modal (ngăn Form1 thao tác)
            // frm.ShowDialog();

            // Hoặc hiển thị dưới dạng cửa sổ bình thường
            frm.Show();
        }

        private void picAvatar_Click(object sender, EventArgs e)
        {

        }

    }
}
