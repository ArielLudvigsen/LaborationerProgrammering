//Hantering av lista med studenter

using AlgoritmerStudentLista;

Console.Title = ("Student Program");
Console.WriteLine("Välkommen till Student Programmet.");

List<Student> studentCollection = new List<Student>();


//Meny-loop med 3 alternativ
while (true)
{
    Console.WriteLine("Vad vill du göra?");
    Console.WriteLine("[1] Registrera ny student till listan.");
    Console.WriteLine("[2] Sortera listan av studenter baserat på betyg.");
    Console.WriteLine("[3] Avsluta programmet.");

    string input = Console.ReadLine();

    if (input == "1")
    {
        //we need to get the values of the name and the grade, so we save them into two separate variables.
        //These variables could be called whatever but its best to call them what they represent, e.g studentName and studentGrade.
        Console.WriteLine("Skriv elevens fulla namn: ");
        string studentName = Console.ReadLine();
        
        Console.WriteLine("Ge eleven ett betyg (A-F): ");
        string studentGrade = Console.ReadLine();

        //Since we have the name and the grade, now we need to actually create a student with them so we use the Class (blueprint)
        //We need this as a variable as well since we want to use it after its been created, therefor its called newStudent with the Data type Student
        //We then take the values the user enterred earlier and create a student by "passing them to the constructor" (adding them within the () where it tells us to).
        Student newStudent = new Student(studentName, studentGrade);
        
        //Since the collection that we have on line 8 is expecting 2 strings, we need to determine what those strings are.
        //And since a class can have an infinite amount of properties, like age, height, favourite class etc, we need to specify which properties we're adding to the list of students.
        //in our case we only want to save the name and the grade so we add those two properties from our newly created student.
        studentCollection.Add(newStudent); //Adds a specific part of "Student"-class to Dictionary
    }
    else if (input == "2")
    {
        studentCollection.Sort((a,b)=>a.Grade.CompareTo(b.Grade));//Magical Quick Sort tool, yay
        //Start with what you want to do something TO. So if you want to add,sort,change,remove TO the list you start with the list.whateveractionyouwanttodo.
        //The same way you did when you wanted to do something to strings before. F.ex you wanted to take out first half OF the string, so you did stringvariable.substring(blablabla)
        foreach (var item in studentCollection)
        {
            Console.WriteLine(item.GetDescription());
        }
    }

    else if (input == "3")
    {
        Console.WriteLine("Programmet avslutas.");
        break;
    }
    else Console.WriteLine("Fel. Mata in ett gyldigt tal (1-3): ");
};

//void SortByGrade() ////Bubble Sort, brain does not compute
//{
//    for (int i=0; i<studentCollection.Count-1;i++)
//    {
//        for(int j=0; j<studentCollection.Count-1-i;j++)
//        {
//            if (studentCollection[j].Grade.CompareTo(studentCollection[j+1].Grade)>0)
//            {
//                Student temp = studentCollection[j];
//                studentCollection[j] = studentCollection[j + 1];
//                studentCollection[j + 1] = temp;
//            }
//        }
//    }
//}