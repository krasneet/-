namespace Диплом.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Поставщик
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Поставщик()
        {
            Товар = new HashSet<Товар>();
        }

        [Key]
        public int id_поставщика { get; set; }

        [Required]
        [StringLength(100)]
        public string наименование { get; set; }

        [StringLength(100)]
        public string контактное_лицо { get; set; }

        [StringLength(20)]
        public string телефон { get; set; }

        [StringLength(100)]
        public string электронная_почта { get; set; }

        [StringLength(200)]
        public string адрес { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Товар> Товар { get; set; }
    }
}
