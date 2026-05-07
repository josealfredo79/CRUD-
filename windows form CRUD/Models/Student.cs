using System;

namespace windows_form_CRUD.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime BirthDate { get; set; }
        public string Career { get; set; }
        public int Semester { get; set; }
        public double GPA { get; set; }
        public string Status { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}
