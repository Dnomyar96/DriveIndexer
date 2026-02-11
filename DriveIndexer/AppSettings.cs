using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriveIndexer
{
    internal class AppSettings
    {
        public string LogFileDir { get; set; } = "Logs";

        public string DriveToIndex { get; set; } = @"D:\";

        public string ResultsDir { get; set; } = "Results";

        public int AmountOfResultsToKeep { get; set; } = 52;
    }
}
