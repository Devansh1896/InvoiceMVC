namespace invoicemvc.Models
{
    using System;
    
    public partial class GetParty_Result
    {
        public long partyid { get; set; }
        public string partyname { get; set; }
        public long mobileno { get; set; }
        public string address { get; set; }
        public string email { get; set; }
    }
}
