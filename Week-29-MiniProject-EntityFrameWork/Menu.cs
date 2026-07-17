using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Week_29_MiniProject_EntityFrameWork
{
    internal class Menu : MenuFunctions
    {
        AssetManager assetManager = new AssetManager();

        public void DisplayMenu()
        {
            Console.Clear();

            string[] mainMenuOptions =
            {
                "Add Asset",
                "View Assets",
                "Edit Asset",
                "Delete Asset",
                "Exit"
            };
            DisplayOptions("Asset Tracking", mainMenuOptions);
        }

        public void AddAsset()
        {
            Console.Clear();

            assetManager.NewAsset();

            DisplayMenu();
        }


        public void ViewAssets()
        {
            Console.Clear();

            string[] sortOptions =
            {
                "Office",
                "Asset Type",
                "Brand",
                "Price",
                "Purchase Date",
                "Warranty Expiration",
                "Return"
            };

            DisplayOptions("Sort assets by:", sortOptions);


            string choice = CleanInput(Console.ReadLine() ?? "");


            switch (choice)
            {
                case "1":
                    assetManager.ViewAssets("Office");
                    break;

                case "2":
                    assetManager.ViewAssets("Type");
                    break;

                case "3":
                    assetManager.ViewAssets("Brand");
                    break;

                case "4":
                    assetManager.ViewAssets("Price");
                    break;

                case "5":
                    assetManager.ViewAssets("Purchase Date");
                    break;

                case "6":
                    assetManager.ViewAssets("WarrantyExpiration");
                    break;
                case "7":
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }


            DisplayMenu();
        }

        public void EditAsset()
        {
            Console.Clear();

            assetManager.EditingAsset();

            DisplayMenu();
        }

        public void DeleteAsset() 
        {
            Console.Clear();

            assetManager.DeletingAsset();

            DisplayMenu();
        }
    }
}
