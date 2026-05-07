using System;
using System.Collections.Generic;
using System.Linq;
using windows_form_CRUD.Models;

namespace windows_form_CRUD.Data
{
    public class StudentRepository
    {
        private static StudentRepository _instance;
        public static StudentRepository Instance => _instance ?? (_instance = new StudentRepository());

        private readonly List<Student> _students = new List<Student>();
        private int _nextId = 1;

        private StudentRepository()
        {
            SeedData();
        }

        private void SeedData()
        {
            Add(new Student { FirstName = "Ana",     LastName = "García",    Email = "ana.garcia@uni.edu",    Phone = "555-1001", BirthDate = new DateTime(2001, 3, 15), Career = "Ingeniería en Sistemas", Semester = 6, GPA = 9.2, Status = "Activo" });
            Add(new Student { FirstName = "Carlos",  LastName = "Martínez",  Email = "c.martinez@uni.edu",    Phone = "555-1002", BirthDate = new DateTime(2000, 7, 22), Career = "Administración",         Semester = 8, GPA = 8.5, Status = "Activo" });
            Add(new Student { FirstName = "Sofía",   LastName = "López",     Email = "sofia.lopez@uni.edu",   Phone = "555-1003", BirthDate = new DateTime(2002, 1, 10), Career = "Contabilidad",           Semester = 4, GPA = 9.7, Status = "Activo" });
            Add(new Student { FirstName = "Miguel",  LastName = "Hernández", Email = "m.hernandez@uni.edu",   Phone = "555-1004", BirthDate = new DateTime(1999, 11, 5), Career = "Derecho",               Semester = 10,GPA = 7.8, Status = "Egresado" });
            Add(new Student { FirstName = "Valeria", LastName = "Torres",    Email = "v.torres@uni.edu",      Phone = "555-1005", BirthDate = new DateTime(2003, 5, 18), Career = "Medicina",               Semester = 2, GPA = 9.9, Status = "Activo" });
        }

        public List<Student> GetAll() => _students.ToList();

        public Student GetById(int id) => _students.FirstOrDefault(s => s.Id == id);

        public void Add(Student student)
        {
            student.Id = _nextId++;
            _students.Add(student);
        }

        public void Update(Student student)
        {
            int index = _students.FindIndex(s => s.Id == student.Id);
            if (index >= 0) _students[index] = student;
        }

        public void Delete(int id) => _students.RemoveAll(s => s.Id == id);

        public List<Student> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAll();
            query = query.ToLower();
            return _students.Where(s =>
                s.FirstName.ToLower().Contains(query) ||
                s.LastName.ToLower().Contains(query) ||
                s.Email.ToLower().Contains(query) ||
                s.Career.ToLower().Contains(query) ||
                s.Status.ToLower().Contains(query)
            ).ToList();
        }

        public int TotalActive()    => _students.Count(s => s.Status == "Activo");
        public int TotalEgresados() => _students.Count(s => s.Status == "Egresado");
        public double AverageGPA()  => _students.Count == 0 ? 0 : Math.Round(_students.Average(s => s.GPA), 2);
    }
}
