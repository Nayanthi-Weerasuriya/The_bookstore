using System;

namespace BookstoreApp
{
    public class Customer
    {
        private string _nic;
        private string _name;
        private string _address;
        private string _contactNo;

        public string NIC
        {
            get { return _nic; }
            set { _nic = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        
        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }
        
        public string ContactNo
        {
            get { return _contactNo; }
            set { _contactNo = value; }
        }

        public Customer(string nic, string name, string address, string contactNo)
        {
            this.NIC = nic;
            this.Name = name;
            this.Address = address;
            this.ContactNo = contactNo;
        }

        public override string ToString()
        {
            return $"NIC: {NIC}\nName: {Name}\nAddress: {Address}\nContact No: {ContactNo}";
        }
    }
}
