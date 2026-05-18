namespace Диплом.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Пользователь
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Пользователь()
        {
            Операция = new HashSet<Операция>();
        }

        [Key]
        public int id_пользователя { get; set; }

        [Required]
        [StringLength(50)]
        public string логин { get; set; }

        [Required]
        [StringLength(255)]
        public string хеш_пароля { get; set; }

        public int id_роли { get; set; }

        [Required]
        [StringLength(100)]
        public string фио { get; set; }

        public bool активен { get; set; }

        public DateTime дата_создания { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Операция> Операция { get; set; }

        public virtual Роль Роль { get; set; }
    }
}
