Console.WriteLine("Welcome to the login page!");

string[] usernames = new string[100];
string[] passwords = new string[100];
int userCount = 0;

bool hasExited = false;

//Menuloop
while (!hasExited)
{
    Console.WriteLine("What would you like to do?");
    Console.WriteLine("Login Menu:");
    Console.WriteLine("[1] Sign Up");
    Console.WriteLine("[2] Log In");
    Console.WriteLine("[3] Exit");
    Console.Write("Enter a numbered option (1-3): ");

    string input = Console.ReadLine();

    //Sign Up
    if (input == "1")
    {
        Console.WriteLine("____Sign Up____");
        if (userCount >= usernames.Length) //Since arrays needs an amount, a maximum limit of users was created.
        {
            Console.WriteLine("Sorry, the list of users is full.");
            continue;
        }

        Console.Write("Enter a username: ");
        string newUsername = Console.ReadLine();


    //Checks if username is already taken.
        bool exists = false;
        for (int i = 0; i < userCount; i++)
        {
            if (usernames[i] == newUsername)
            {
                exists = true;
                break;
            }
        }

        if (exists)
        {
            Console.WriteLine("The username is already taken. Try again.");
            continue;
        }

        Console.Write("Enter a password: ");
        string newPassword = Console.ReadLine();

        //Saves usernames and passwords in the next available box.
        usernames[userCount] = newUsername;
        passwords[userCount] = newPassword;
        userCount++;

        Console.WriteLine("Your account was successfully created!");
    }

    //Login
    else if (input == "2")
    {
        Console.WriteLine("____Log In____");

        Console.Write("Username: ");
        string usernameCheck = Console.ReadLine();
        Console.Write("Enter your Password: ");
        string passwordCheck = Console.ReadLine();

        //Loops through all registered users. Username AND password must match in the same box.
        bool loginSuccess = false;
        for (int i = 0; i < userCount; i++)
        {
            if (usernames[i] == usernameCheck && passwords[i] == passwordCheck)
            {
                loginSuccess = true; //Match found, search stops.
                break;
            }
        }

        if (loginSuccess)
        {
            Console.WriteLine("Login Successful!");
        }
        else
        {
            Console.WriteLine("Login failed. Wrong username or password. Try again.");
        }

    }
    //Program Exit
    else if (input == "3")
    {
        Console.WriteLine("Goodbye!");
        hasExited = true;
    }
    else Console.Write("Invalid entry. Please enter a valid number option (1-3). ");
}