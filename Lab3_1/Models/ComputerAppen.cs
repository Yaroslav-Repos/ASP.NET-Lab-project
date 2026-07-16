using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab3_1.Models
{
    public class ComputerFilter
    {
        public string ComputerName { get; set; }
        public int? Year { get; set; }
    }

    public class ComputerList
    {
        public IEnumerable<Computer> Computers { get; set; }
        public ComputerFilter Filter { get; set; }
    }
}