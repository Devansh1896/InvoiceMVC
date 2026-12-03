namespace invoicemvc.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class invoice
    {
        public long invoiceid { get; set; }
        public Nullable<long> invoiceamount { get; set; }
    }
}
