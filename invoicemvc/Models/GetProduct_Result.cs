namespace invoicemvc.Models
{
    using System;
    
    public partial class GetProduct_Result
    {
        public long productid { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public Nullable<long> rates { get; set; }
    }
}
