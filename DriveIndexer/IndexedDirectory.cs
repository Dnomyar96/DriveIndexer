using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DriveIndexer
{
    internal class IndexedDirectory : IndexedItem
    {
        public IndexedDirectory(string name, string path) 
            : base(name, path)
        { }

        public List<IndexedDirectory> SubDirectories { get; } = new();

        public List<IndexedFile> Files { get; } = new();

        public bool CanAccess { get; set; } = true;

        [JsonIgnore]
        public Exception? EncounteredException { get; set; }
    }
}
