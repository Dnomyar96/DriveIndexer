namespace DriveIndexer
{
    internal class IndexedFile : IndexedItem
    {
        public IndexedFile(string name, string path, string extension) 
            : base(name, path)
        {
            Extension = extension;
        }

        public string Extension { get; set; }
    }
}