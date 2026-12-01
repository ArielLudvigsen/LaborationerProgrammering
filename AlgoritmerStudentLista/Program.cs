//Hantering av lista med studenter

using AlgoritmerStudentLista;

Console.Title = ("Student Program");
Console.WriteLine("Välkommen till Student Programmet.");

StudentRegistry studentregistry = new StudentRegistry();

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
        Console.WriteLine("Skriv elevens fulla namn: ");
        string studentName = Console.ReadLine();
        
        Console.WriteLine("Ge eleven ett betyg (A-F): ");
        string studentGrade = Console.ReadLine();

        studentregistry.AddStudent(studentName, studentGrade);
    }
    else if (input == "2")
    {
        studentregistry.StudentSort();
    }

    else if (input == "3")
    {
        Console.WriteLine("Programmet avslutas.");
        break;
    }
    else Console.WriteLine("Fel. Mata in ett gyldigt tal (1-3): ");
};
