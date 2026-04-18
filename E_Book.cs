using System;

namespace BookstoreApp
{
    public class E_Book : Book
    {
        private int _fileSize_mb;

        public int FileSize_mb
        {
            get { return _fileSize_mb; }
            set { _fileSize_mb = value; }
        }

        public E_Book(string isbn, string name, double unitPrice, int availableCopies, int fileSize_mb) 
            : base(isbn, name, unitPrice, availableCopies)
        {
            this.FileSize_mb = fileSize_mb;
        }

        public int CalculateTotalSize(int purchasedQ, int fileSize_mb)
        {
            return purchasedQ * fileSize_mb;
        }
        
        public override string ToString()
        {
            return base.ToString() + $"\nFile Size: {FileSize_mb} MB\nType: E-Book";
        }
    }
}
