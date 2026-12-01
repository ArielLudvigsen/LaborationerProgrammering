using System;
using System.Collections.Generic;
using System.Text;

namespace AlgoritmerStudentLista
{
    internal class StudentRegistry
    {
        List<Student> studentCollection = new List<Student>();
        public void AddStudent(string studentName, string studentGrade)
        {
            Student newStudent = new Student(studentName, studentGrade);
            studentCollection.Add(newStudent);
        }
        public void StudentSort()
        {
            studentCollection.Sort((a, b) => a.Grade.CompareTo(b.Grade));
            foreach (var item in studentCollection)
            {
                Console.WriteLine(item.GetDescription());
            }
        }

    }
}


