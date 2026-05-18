using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Диплом.EF
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model1")
        {
        }

        public virtual DbSet<Категория> Категория { get; set; }
        public virtual DbSet<Операция> Операция { get; set; }
        public virtual DbSet<Пользователь> Пользователь { get; set; }
        public virtual DbSet<Поставщик> Поставщик { get; set; }
        public virtual DbSet<Роль> Роль { get; set; }
        public virtual DbSet<ТипОперации> ТипОперации { get; set; }
        public virtual DbSet<Товар> Товар { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Категория>()
                .Property(e => e.наименование_категории)
                .IsUnicode(false);

            modelBuilder.Entity<Категория>()
                .HasMany(e => e.Товар)
                .WithRequired(e => e.Категория)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Операция>()
                .Property(e => e.номер_документа)
                .IsUnicode(false);

            modelBuilder.Entity<Операция>()
                .Property(e => e.примечание)
                .IsUnicode(false);

            modelBuilder.Entity<Пользователь>()
                .Property(e => e.логин)
                .IsUnicode(false);

            modelBuilder.Entity<Пользователь>()
                .Property(e => e.хеш_пароля)
                .IsUnicode(false);

            modelBuilder.Entity<Пользователь>()
                .Property(e => e.фио)
                .IsUnicode(false);

            modelBuilder.Entity<Пользователь>()
                .HasMany(e => e.Операция)
                .WithRequired(e => e.Пользователь)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Поставщик>()
                .Property(e => e.наименование)
                .IsUnicode(false);

            modelBuilder.Entity<Поставщик>()
                .Property(e => e.контактное_лицо)
                .IsUnicode(false);

            modelBuilder.Entity<Поставщик>()
                .Property(e => e.телефон)
                .IsUnicode(false);

            modelBuilder.Entity<Поставщик>()
                .Property(e => e.электронная_почта)
                .IsUnicode(false);

            modelBuilder.Entity<Поставщик>()
                .Property(e => e.адрес)
                .IsUnicode(false);

            modelBuilder.Entity<Роль>()
                .Property(e => e.наименование_роли)
                .IsUnicode(false);

            modelBuilder.Entity<Роль>()
                .HasMany(e => e.Пользователь)
                .WithRequired(e => e.Роль)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ТипОперации>()
                .Property(e => e.наименование_типа)
                .IsUnicode(false);

            modelBuilder.Entity<ТипОперации>()
                .HasMany(e => e.Операция)
                .WithRequired(e => e.ТипОперации)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Товар>()
                .Property(e => e.артикул)
                .IsUnicode(false);

            modelBuilder.Entity<Товар>()
                .Property(e => e.наименование)
                .IsUnicode(false);

            modelBuilder.Entity<Товар>()
                .Property(e => e.цена_закупки)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Товар>()
                .Property(e => e.цена_продажи)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Товар>()
                .Property(e => e.описание)
                .IsUnicode(false);

            modelBuilder.Entity<Товар>()
                .HasMany(e => e.Операция)
                .WithRequired(e => e.Товар)
                .WillCascadeOnDelete(false);
        }
    }
}
