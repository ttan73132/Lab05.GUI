using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab05.DAL.model;


namespace Lab05.BUS
{
    public class FacultyService
    {
        private Model1 db = new Model1();

        public List<Faculty> GetAll()
        {
            return db.Faculties.ToList();
        }

        public bool Add(Faculty faculty)
        {
            if (db.Faculties.Any(f => f.FacultyID == faculty.FacultyID))
                return false; 

            db.Faculties.Add(faculty);
            db.SaveChanges();
            return true;
        }

        public bool Update(Faculty faculty)
        {
            var f = db.Faculties.Find(faculty.FacultyID);
            if (f == null) return false;

            f.FacultyName = faculty.FacultyName;
            db.SaveChanges();
            return true;
        }

        public bool Delete(int facultyID)
        {
            var f = db.Faculties.Find(facultyID);
            if (f == null) return false;

            db.Faculties.Remove(f);
            db.SaveChanges();
            return true;
        }
    }
}

