namespace OOOShoses.Data
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Product
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Product()
        {
            OrderDetails = new HashSet<OrderDetail>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ProductId { get; set; }

        [StringLength(100)]
        public string Article { get; set; }

        [StringLength(255)]
        public string Title { get; set; }

        [Column("Units ")]
        [StringLength(10)]
        public string Units_ { get; set; }

        public double? Price { get; set; }

        public int? SupplierId { get; set; }

        public int? ManufacturerId { get; set; }

        public int? CategoryId { get; set; }

        public int? Discount { get; set; }

        public int? Quantity { get; set; }

        [Column(" Description")]
        [StringLength(255)]
        public string C_Description { get; set; }

        [StringLength(255)]
        public string Photo { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public double? DiscountPrice { get; set; }

        public virtual Categorie Categorie { get; set; }

        public virtual Manufacturer Manufacturer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        public virtual Suppliere Suppliere { get; set; }
    }
}
