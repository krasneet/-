namespace Диплом.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Товар
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Товар()
        {
            Операция = new HashSet<Операция>();
        }

        [Key]
        public int id_товара { get; set; }

        [Required]
        [StringLength(50)]
        public string артикул { get; set; }

        [Required]
        [StringLength(200)]
        public string наименование { get; set; }

        public int id_категории { get; set; }

        public int? id_поставщика { get; set; }

        public decimal цена_закупки { get; set; }

        public decimal цена_продажи { get; set; }

        public int количество { get; set; }

        [Column(TypeName = "text")]
        public string описание { get; set; }

        public DateTime дата_создания { get; set; }

        public DateTime дата_обновления { get; set; }

        public virtual Категория Категория { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Операция> Операция { get; set; }

        public virtual Поставщик Поставщик { get; set; }
    }
}
