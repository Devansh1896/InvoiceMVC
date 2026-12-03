namespace invoicemvc.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class party
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public party()
        {
            this.mappings = new HashSet<mapping>();
        }
    
        public long partyid { get; set; }
        public string partyname { get; set; }
        public long mobileno { get; set; }
        public string address { get; set; }
        public string email { get; set; }
    
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<mapping> mappings { get; set; }
    }
}
