using AlgoritmerStudentLista;
using System;
using System.Collections.Generic;
using System.Text;

namespace AlgoritmerStudentLista
{
    //Blueprint of type Student
    internal class Student
    {
        //A student has a name and a grade
       public string Name;
       public string Grade;

        //When anyone is creating a instance (a version) of Student,
        //they HAVE to assign a value to the name and the grade. We then take the passed in parameters (Name, Grade)
        //and assign those to the variables we created in this class. So we do variable = parameter.
        //(parameter is just temporary values we get sent from somewhere else while variables are there for as long as we want them to be,
        //therefor we want to save the temporary into the "permanent")
        public Student(string name, string grade)
        {
            Name = name;
            Grade = grade;
        }



        public string GetDescription()
        {
            return $"Student: {Name} , Grade: {Grade}";
        }
    }

}