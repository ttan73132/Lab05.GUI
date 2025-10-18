using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Lab05.BUS;
using Lab05.DAL.model;

namespace Lab05.GUI
{
    public partial class Form2 : Form // giữ tên Form2 như trong designer
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private readonly MajorService majorService = new MajorService();

        private List<Student> currentStudents = new List<Student>();
        private List<Major> currentMajors = new List<Major>();

        public Form2()
        {
            InitializeComponent();

            this.Load += Form2_Load;
            this.comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            this.button1.Click += Button1_Click; // nút register
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                var listFacultys = facultyService.GetAll();
                FillFacultyCombobox(listFacultys);

                // Tạo cột checkbox trong DataGridView
                dataGridView1.Columns.Clear();
                DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                chk.HeaderText = "Chọn";
                chk.Width = 50;
                dataGridView1.Columns.Add(chk);

                dataGridView1.Columns.Add("StudentID", "MSSV");
                dataGridView1.Columns.Add("FullName", "Họ tên");
                dataGridView1.Columns.Add("MajorName", "Chuyên ngành");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FillFacultyCombobox(List<Faculty> listFacultys)
        {
            this.comboBox1.DataSource = listFacultys;
            this.comboBox1.DisplayMember = "FacultyName";
            this.comboBox1.ValueMember = "FacultyID";
        }

        // Khi chọn Khoa
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null) return;

            // Kiểm tra kiểu dữ liệu SelectedValue
            if (comboBox1.SelectedValue is int facultyId)
            {
                // Nếu chọn item placeholder "-- Chọn Khoa --"
                if (facultyId == 0)
                {
                    comboBox2.DataSource = null;
                    dataGridView1.Rows.Clear();
                    return;
                }

                // Load chuyên ngành của khoa vào comboBox2
                currentMajors = majorService.GetAllByFaculty(facultyId);
                comboBox2.DataSource = currentMajors;
                comboBox2.DisplayMember = "Name";
                comboBox2.ValueMember = "MajorID";

                // Load sinh viên chưa có chuyên ngành
                currentStudents = studentService.GetAllHasNoMajor(facultyId);
                BindGrid(currentStudents);
            }
        }

        private void BindGrid(List<Student> students)
        {
            dataGridView1.Rows.Clear();
            foreach (var s in students)
            {
                int idx = dataGridView1.Rows.Add(false, s.StudentID, s.FullName, s.Major?.Name ?? "");
            }
        }

        // Nút đăng ký chuyên ngành
        private void Button1_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Bạn chưa chọn chuyên ngành!");
                return;
            }
            int majorId = (int)comboBox2.SelectedValue;

            List<Student> selectedStudents = new List<Student>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isChecked = Convert.ToBoolean(row.Cells[0].Value);
                if (isChecked)
                {
                    string studentId = row.Cells[1].Value.ToString();
                    var student = currentStudents.FirstOrDefault(s => s.StudentID == studentId);
                    if (student != null)
                        selectedStudents.Add(student);
                }
            }

            if (selectedStudents.Count == 0)
            {
                MessageBox.Show("Bạn chưa chọn sinh viên nào!");
                return;
            }

            // Cập nhật MajorID cho sinh viên
            foreach (var student in selectedStudents)
            {
                student.MajorID = majorId;
                studentService.Save(student);
            }

            MessageBox.Show("Đăng ký chuyên ngành thành công!");
            // Refresh danh sách sinh viên chưa có chuyên ngành
            currentStudents = studentService.GetAllHasNoMajor((int)comboBox1.SelectedValue);
            BindGrid(currentStudents);
        }
    }
}
