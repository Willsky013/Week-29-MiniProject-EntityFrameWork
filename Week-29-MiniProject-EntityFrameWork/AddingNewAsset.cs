namespace Week_29_MiniProject_EntityFrameWork
{
    internal class AddingNewAsset : MenuFunctions
    {
        public Asset? AddNewAsset()
        {
            using var db = new MyDBContext();

            Office? selectedOffice = SelectOffice(db);
            if (selectedOffice == null) return null;

            Type? assetType = SelectAssetType();
            if (assetType == null) return null;

            Console.WriteLine("Asset info, enter Blank for unknown.");

            string? brand = AssetData("Brand");
            if (brand == null) return null;

            string? model = AssetData("Model");
            if (model == null) return null;

            string? serialNumber = AssetData("Serial Number");
            if (serialNumber == null) return null;

            decimal? priceUSD = AssetPriceUSD();
            if (priceUSD == null) return null;

            string? employee = AssetData("Employee");
            if (employee == null) return null;

            DateTime? purchaseDate = AssetPurchaseDate();
            if (purchaseDate == null) return null;

            DateTime? warrantyExpiration = AssetWarrantyExpiration();
            if (warrantyExpiration == null) return null;


            Asset asset = assetType.Name switch
            {
                nameof(Laptop) => new Laptop(),
                nameof(Desktop) => new Desktop(),
                nameof(Iphone) => new Iphone(),
                nameof(Samsung) => new Samsung(),
                nameof(Tablet) => new Tablet(),

                _ => throw new Exception("Unknown asset type")
            };

            asset.Brand = brand;
            asset.Model = model;
            asset.SerialNumber = serialNumber;
            asset.PriceUSD = priceUSD.Value;
            asset.Employee = employee;
            asset.PurchaseDate = purchaseDate.Value;
            asset.WarrantyExpiration = warrantyExpiration.Value;
            asset.OfficeId = selectedOffice.Id;
            asset.Office = selectedOffice;

            db.Assets.Add(asset);
            db.SaveChanges();

            Console.WriteLine("Asset added successfully!");

            return asset;
        }

        public Office? SelectOffice(MyDBContext db)
        {
            List<Office> offices = db.Offices.ToList();

            Console.WriteLine("Select an office: ");
            for (int i = 0; i < offices.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {offices[i].Name} ({offices[i].Country})");
            }

            while (true)
            {
                Console.Write("Office:");
                string input = CleanInput(Console.ReadLine() ?? "");
                Console.WriteLine("");

                if (input == "Q") return null;

                if (int.TryParse(input, out int selectedIndex) && selectedIndex >= 1 && selectedIndex <= offices.Count)
                    return offices[selectedIndex - 1];
                else
                    Console.WriteLine("Invalid selection. Please try again.");
            }
        }
        public Type? SelectAssetType()
        {
            Type[] assetTypes =
            {
                typeof(Laptop),
                typeof(Desktop),
                typeof(Iphone),
                typeof(Samsung),
                typeof(Tablet)
            };

            Console.WriteLine("Select an asset type: ");
            for (int i = 0; i < assetTypes.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {assetTypes[i].Name}");
            }

            while (true)
            {
                Console.Write("Type:");
                string input = CleanInput(Console.ReadLine() ?? "");
                Console.WriteLine("");

                if (input == "Q")
                    return null;

                if (int.TryParse(input, out int index) && index >= 1 && index <= assetTypes.Length)
                    return assetTypes[index - 1];

                Console.WriteLine("Invalid selection.");
            }
        }

        public string? AssetData(string prompt)
        {
            Console.Write($"{prompt}: ");
            string input = CleanInput(Console.ReadLine() ?? "");

            if (input == "Q") return null;
            if (string.IsNullOrWhiteSpace(input)) return "Unknown";

            return input;
        }
        public decimal? AssetPriceUSD()
        {
            Console.Write("Price (USD): ");

            while (true)
            {
                string input = CleanInput(Console.ReadLine() ?? "");

                if (input == "Q") return null;
                if (string.IsNullOrWhiteSpace(input)) return 0;
                if (decimal.TryParse(input, out decimal price))
                    return price;
                Console.WriteLine("Invalid price. Please enter a valid number.");
            }
        }

        public DateTime? AssetPurchaseDate()
        {
            Console.WriteLine("");
            Console.WriteLine("Blank will use today's date.");
            Console.Write("Purchase Date (YYYY-MM-DD): ");

            while (true)
            {
                string input = CleanInput(Console.ReadLine() ?? "");

                if (input == "Q")
                    return null;

                if (string.IsNullOrWhiteSpace(input))
                    return DateTime.Today;

                if (DateTime.TryParseExact(input,"yyyy-MM-dd",null,System.Globalization.DateTimeStyles.None,out DateTime date))
                    return date;

                Console.WriteLine("Invalid date. Please use YYYY-MM-DD.");
            }
        }
        public DateTime? AssetWarrantyExpiration()
        {
            Console.WriteLine("");
            Console.WriteLine("Blank will use today's date.");
            Console.Write("Warranty Expiration Date (YYYY-MM-DD): ");

            while (true)
            {
                string input = CleanInput(Console.ReadLine() ?? "");

                if (input == "Q")
                    return null;

                if (string.IsNullOrWhiteSpace(input))
                    return DateTime.Today;

                if (DateTime.TryParseExact(input, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime date))
                    return date;

                Console.WriteLine("Invalid date. Please use YYYY-MM-DD.");
            }
        }
    }
}