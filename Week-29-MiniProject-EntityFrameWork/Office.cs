using System;
using System.Collections.Generic;
using System.Text;

namespace Week_29_MiniProject_EntityFrameWork
{
    internal class Office
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Country { get; set; } = "";

        public string Currency { get; set; } = "";


        public List<Asset> Assets { get; set; } = new();
    }
}
