namespace invoicemvc.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class mapping
    {
        public long mappingid { get; set; }
        public Nullable<long> prtid { get; set; }
        public Nullable<long> prdid { get; set; }
    
        public virtual product product { get; set; }
        public virtual party party { get; set; }
    }
}
