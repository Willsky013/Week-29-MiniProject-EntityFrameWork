using Week_29_MiniProject_EntityFrameWork;

Menu menu = new Menu();
menu.DisplayMenu();

bool exit = false;

while (!exit)
{
    switch (menu.CleanInput(Console.ReadLine() ?? ""))
    {
        case "1":
            menu.AddAsset();
            break;
        case "2":
            menu.ViewAssets();
            break;
        case "3":
            menu.EditAsset();
            break; 
        case "4":
            menu.DeleteAsset();
            break;
        case "5":
            Console.WriteLine("Exiting...");
            exit = true;
            break;
        default:
            Console.WriteLine("Invalid option, please try again.");
            break;
    }
}