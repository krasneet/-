namespace Диплом.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Операция
    {
        [Key]
        public int id_операции { get; set; }

        public int id_типа_операции { get; set; }

        public int id_товара { get; set; }

        public int количество { get; set; }

        public DateTime дата_операции { get; set; }

        [StringLength(50)]
        public string номер_документа { get; set; }

        public int id_пользователя { get; set; }

        [Column(TypeName = "text")]
        public string примечание { get; set; }

        public virtual Пользователь Пользователь { get; set; }

        public virtual ТипОперации ТипОперации { get; set; }

        public virtual Товар Товар { get; set; }
    }
}
