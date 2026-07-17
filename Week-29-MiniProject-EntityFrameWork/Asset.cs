using System;
using System.Collections.Generic;
using System.Text;

namespace Week_29_MiniProject_EntityFrameWork
{
    internal abstract class Asset
    {
        public int Id { get; set; }

        public string Brand { get; set; } = "";

        public string Model { get; set; } = "";

        public string SerialNumber { get; set; } = "";

        public decimal PriceUSD { get; set; }

        //public decimal PriceLocal { get; set; }

        public string? Employee { get; set; }

        public DateTime PurchaseDate { get; set; }

        public DateTime WarrantyExpiration { get; set; }


        // Foreign key to Office
        public int OfficeId { get; set; }

        public Office Office { get; set; } = null!;
    }
}
