using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriveIndexer
{
    internal class IndexedItem(string name, string path)
    {
        public string Name { get; } = name;

        public string Path { get; } = path;
    }
}
