using Microsoft.EntityFrameworkCore;

namespace Week_29_MiniProject_EntityFrameWork
{
    internal class AssetManager : MenuFunctions
    {
        public void NewAsset()
        {
            AddingNewAsset addingNewAsset = new AddingNewAsset();

            Console.WriteLine("Adding New Asset, enter Q at any time to return");
            Console.WriteLine("");

            Asset? newAsset = addingNewAsset.AddNewAsset();

            if (newAsset != null)
            {
                Console.WriteLine("Added Asset:");

                ShowAsset(newAsset);

                Console.WriteLine("Asset saved to database, Press any key to continue... ");
                Console.ReadKey();
            }
            else {
                Console.WriteLine("Aborting asset addition, returning to main menu.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }


        public void ViewAssets(string sort)
        {
            using var db = new MyDBContext();

            List<Asset> assets = db.Assets.Include(a => a.Office).ToList();

            assets = sort switch
            {
                "Office" =>
                    assets.OrderBy(a => a.Office.Name).ThenBy(a => a.PurchaseDate).ToList(),
                "Type" =>
                    assets.OrderBy(a => a.GetType().Name).ThenBy(a => a.PurchaseDate).ToList(),
                "PurchaseDate" =>
                    assets.OrderBy(a => a.PurchaseDate).ToList(),
                "WarrantyExpiration" =>
                    assets.OrderBy(a => a.WarrantyExpiration).ToList(),
                "Price" =>
                    assets.OrderByDescending(a => a.PriceUSD).ToList(),
                "Brand" =>
                    assets.OrderBy(a => a.Brand).ToList(),_ => assets
            };

            ShowAssets(assets);
        }


        public void EditingAsset()
        {
            using var db = new MyDBContext();
            AddingNewAsset newAssetData = new AddingNewAsset();

            Console.WriteLine("Enter asset ID to edit or Q at any time to return/abort change:");

            Asset? asset = FindingAsset(db);
            if (asset == null)return;

            string[] editOptions =
            {
                "Office",
                "Brand",
                "Model",
                "Serial Number",
                "Price USD",
                "Employee",
                "Purchase Date",
                "Warranty Expiration",
                "Return"
            };
            DisplayOptions("null", editOptions);

            while (true)
            {
                switch (CleanInput(Console.ReadLine() ?? ""))
                {
                    case "1":
                    {
                        Office? office = newAssetData.SelectOffice(db);

                        if (office != null)
                        {
                            asset.Office = office;
                            asset.OfficeId = office.Id;
                        }

                        break;
                    }
                    case "2":
                    {
                        string? brand = newAssetData.AssetData("New Brand: ");
                        if (brand != null)
                            asset.Brand = brand;
                        break;
                    }
                    case "3":
                    {
                        string? model = newAssetData.AssetData("New Model: ");
                        if (model != null)
                            asset.Model = model;
                        break;
                    }
                    case "4":
                    {
                        string? serialNumber = newAssetData.AssetData("New Serial Number: ");
                        if (serialNumber != null)
                            asset.SerialNumber = serialNumber;
                        break;
                    }
                    case "5":
                    {
                        decimal? price = newAssetData.AssetPriceUSD();

                        if (price != null)
                            asset.PriceUSD = price.Value;

                        break;
                    }
                    case "6":
                    {
                        string? employee = newAssetData.AssetData("New Employee: ");
                        if (employee != null)
                            asset.Employee = employee;

                        break;
                    }
                    case "7":
                    {
                        DateTime? date = newAssetData.AssetPurchaseDate();

                        if (date != null)
                            asset.PurchaseDate = date.Value;

                        break;
                    }
                    case "8":
                    {
                        DateTime? date = newAssetData.AssetWarrantyExpiration();

                        if (date != null)
                            asset.WarrantyExpiration = date.Value;

                        break;
                    }
                    case "9" or "Q":
                    {
                        continue;
                    }
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

                Console.WriteLine("Continue editing? (Y/N)");
                if (CleanInput(Console.ReadLine() ?? "") != "Y")
                    break;
                Console.Write("New Option:");
            }

            ShowAsset(asset);

            db.SaveChanges();

            Console.WriteLine("Asset updated, Press any key to continue...");
            Console.ReadLine();
        }


        public void DeletingAsset()
        {
            using var db = new MyDBContext();

            Console.WriteLine("Enter asset ID to delete or Q to return");
           
            Asset? asset = FindingAsset(db);
            if (asset == null) return;

            Console.WriteLine("Delete asset? (Y/N)");

            if (CleanInput(Console.ReadLine() ?? "") == "Y")
            {
                db.Assets.Remove(asset);
                db.SaveChanges();
                Console.WriteLine("Asset deleted, Press any key to continue...");
            }
            else
            {
                Console.WriteLine("Asset deletion cancelled., Press any key to continue...");
            }
            Console.ReadLine();
        }


        public Asset? FindingAsset(MyDBContext db)
        {
            int id;
            string input;

            Console.Write("ID: ");

            while (!int.TryParse(input = CleanInput(Console.ReadLine() ?? ""), out id))
            {
                if (input == "Q") return null;

                Console.WriteLine("Invalid ID.");
            }

            Asset? asset = db.Assets.Include(a => a.Office).FirstOrDefault(a => a.Id == id);

            if (asset == null)
            {
                Console.WriteLine("Asset not found, press any key to continue...");
                Console.ReadLine();
                return null;
            }

            Console.Clear();
            ShowAsset(asset);
            return asset;
        }
        public void ShowAsset(Asset asset)
        {
            AddLine();

            Console.WriteLine(
                $"{"ID",-5}" +
                $"{"Office",-18}" +
                $"{"Type",-15}" +
                $"{"Brand",-18}" +
                $"{"Model",-18}" +
                $"{"Serial",-20}" +
                $"{"Price USD",-12}"
            );

            AddLine();

            Console.WriteLine(
                $"{asset.Id,-5}" +
                $"{asset.Office.Name,-18}" +
                $"{asset.GetType().Name,-15}" +
                $"{asset.Brand,-18}" +
                $"{asset.Model,-18}" +
                $"{asset.SerialNumber,-20}" +
                $"{asset.PriceUSD,-12:C}"
            );

            Console.WriteLine();

            Console.WriteLine($"Purchase Date: {asset.PurchaseDate:yyyy-MM-dd}");
            Console.WriteLine($"Warranty Expiration: {asset.WarrantyExpiration:yyyy-MM-dd}");
            Console.WriteLine($"Assigned Employee: {asset.Employee ?? "None"}");

            AddLine();
        }
        public void ShowAssets(List<Asset> assets)
        {
            Console.Clear();

            int idWidth = 5;
            int officeWidth = 18;
            int employeeWidth = 18;
            int typeWidth = 12;
            int brandWidth = 13;
            int modelWidth = 15;
            int serialWidth = 18;
            int priceWidth = 12;
            int dateWidth = 15;
            int statusWidth = 10;

            AddLine();

            Console.WriteLine(
                "ID".PadRight(idWidth) +
                "Office".PadRight(officeWidth) +
                "Employee".PadRight(employeeWidth) +
                "Type".PadRight(typeWidth) +
                "Brand".PadRight(brandWidth) +
                "Model".PadRight(modelWidth) +
                "Serial".PadRight(serialWidth) +
                "Price USD".PadRight(priceWidth) +
                "Purchase Date".PadRight(dateWidth) +
                "Warranty".PadRight(dateWidth) +
                "Status".PadRight(statusWidth)
            );

            AddLine();

            foreach (var asset in assets)
            {
                Console.Write(
                    asset.Id.ToString().PadRight(idWidth) +
                    asset.Office.Name.PadRight(officeWidth) +
                    (asset.Employee ?? "None").PadRight(employeeWidth) +
                    asset.GetType().Name.PadRight(typeWidth) +
                    asset.Brand.PadRight(brandWidth) +
                    asset.Model.PadRight(modelWidth) +
                    asset.SerialNumber.PadRight(serialWidth) +
                    asset.PriceUSD.ToString("C").PadRight(priceWidth) +
                    asset.PurchaseDate.ToString("yyyy-MM-dd").PadRight(dateWidth) +
                    asset.WarrantyExpiration.ToString("yyyy-MM-dd").PadRight(dateWidth)
                );
                AssetStatus(asset, statusWidth);
                Console.WriteLine();

            }
            AddLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        public void AssetStatus(Asset asset, int width)
        {
            if (asset.WarrantyExpiration < DateTime.Today)
                Console.ForegroundColor = ConsoleColor.Red;
            else if (asset.WarrantyExpiration <= DateTime.Today.AddMonths(3))
                Console.ForegroundColor = ConsoleColor.Yellow;
            else
                Console.ForegroundColor = ConsoleColor.Green;

            string status =
                asset.WarrantyExpiration < DateTime.Today
                ? "Expired"
                : asset.WarrantyExpiration <= DateTime.Today.AddMonths(3)
                    ? "Expiring Soon"
                    : "Active";

            Console.Write(status.PadRight(width));

            Console.ResetColor();
        }
    }
}
