using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab05.DAL.model;


namespace Lab05.BUS
{
    public class MajorService
    {
        private Model1 db = new Model1();

        public List<Major> GetAll()
        {
            return db.Majors.ToList();
        }

        public List<Major> GetAllByFaculty(int facultyID)
        {
            return db.Majors.Where(m => m.FacultyID == facultyID).ToList();
        }

        public bool Add(Major major)
        {
            if (db.Majors.Any(m => m.FacultyID == major.FacultyID && m.MajorID == major.MajorID))
                return false;

            db.Majors.Add(major);
            db.SaveChanges();
            return true;
        }

        public bool Update(Major major)
        {
            var m = db.Majors.Find(major.FacultyID, major.MajorID);
            if (m == null) return false;

            m.Name = major.Name;
            db.SaveChanges();
            return true;
        }

        public bool Delete(int facultyID, int majorID)
        {
            var m = db.Majors.Find(facultyID, majorID);
            if (m == null) return false;

            db.Majors.Remove(m);
            db.SaveChanges();
            return true;
        }
    }
}

