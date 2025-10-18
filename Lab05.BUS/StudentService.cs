using Lab05.DAL.model;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS
{
    public class StudentService
    {
        // Lấy tất cả sinh viên chưa có chuyên ngành
        public List<Student> GetAllHasNoMajor()
        {
            return db.Students.Where(s => s.MajorID == 0).ToList();
        }

        // Lấy sinh viên chưa có chuyên ngành theo khoa
        public List<Student> GetAllHasNoMajor(int facultyId)
        {
            return db.Students
                     .Where(s => s.MajorID == 0 && s.FacultyID == facultyId)
                     .ToList();
        }

        private Model1 db = new Model1();

   
        public List<Student> GetAll()
        {
            return db.Students.ToList();
        }

        public List<Student> GetUnassigned()
        {
            return db.Students.Where(s => s.MajorID == 0).ToList();
        }

        public Student GetById(string studentID)
        {
            return db.Students.Find(studentID);
        }


        public bool Save(Student student)
        {
            var s = db.Students.Find(student.StudentID);
            if (s == null)
            {
                db.Students.Add(student); 
            }
            else
            {
                s.FullName = student.FullName;
                s.AverageScore = student.AverageScore;
                s.FacultyID = student.FacultyID;
                s.MajorID = student.MajorID;
                s.Avatar = student.Avatar;
            }
            db.SaveChanges();
            return true;
        }

        // Xóa sinh viên
        public bool Delete(string studentID)
        {
            var s = db.Students.Find(studentID);
            if (s == null) return false;

            db.Students.Remove(s);
            db.SaveChanges();
            return true;
        }
    }
}
