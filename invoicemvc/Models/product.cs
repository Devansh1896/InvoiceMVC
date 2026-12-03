namespace invoicemvc.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class product
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public product()
        {
            this.mappings = new HashSet<mapping>();
        }
    
        public long productid { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public Nullable<long> rates { get; set; }
    
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<mapping> mappings { get; set; }
    }
}
