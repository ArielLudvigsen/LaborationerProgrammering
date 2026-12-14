using INLBibliotekshanteringssystem;
using System.Threading.Channels;



Console.WriteLine("Hello, World!");

Console.Title = "Bibliotekshanteringssystem";

Console.WriteLine("Welcome to TUC Library!");
LibraryContext libraryContext = new LibraryContext();
AccountManager accountManager = new AccountManager(libraryContext);
Library library = new Library(libraryContext);
Menu menu = new Menu(accountManager, library);

menu.ShowMenu();
