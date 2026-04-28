using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using TransLogisticIS.Models;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Data
{
    public partial class TransLogisticContext : DbContext
    {
        public TransLogisticContext()
        {
        }

        public TransLogisticContext(DbContextOptions<TransLogisticContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Avtorizatsiya> Avtorizatsiya { get; set; }
        public virtual DbSet<Gruz> Gruz { get; set; }
        public virtual DbSet<KategoriyaGruza> KategoriyaGruza { get; set; }
        public virtual DbSet<Marka> Marka { get; set; }
        public virtual DbSet<Marshrut> Marshrut { get; set; }
        public virtual DbSet<Oplata> Oplata { get; set; }
        public virtual DbSet<Pogruzka> Pogruzka { get; set; }
        public virtual DbSet<Polzovatel> Polzovatel { get; set; }
        public virtual DbSet<Razgruzka> Razgruzka { get; set; }
        public virtual DbSet<Reys> Reys { get; set; }
        public virtual DbSet<SposobOplaty> SposobOplaty { get; set; }
        public virtual DbSet<Status> Status { get; set; }
        public virtual DbSet<TipPolzovatelya> TipPolzovatelya { get; set; }
        public virtual DbSet<TipPricepa> TipPricepa { get; set; }
        public virtual DbSet<TransportnoeSredstvo> TransportnoeSredstvo { get; set; }
        public virtual DbSet<TrassovyyList> TrassovyyList { get; set; }
        public virtual DbSet<VoditelskoeUdostoverenie> VoditelskoeUdostoverenie { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseNpgsql("Host=127.0.0.1; Port=5432; Database=postgres; Username=postgres; Password=6752");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("adminpack");

            modelBuilder.Entity<Avtorizatsiya>(entity =>
            {
                entity.HasKey(e => e.IdAvtorizacii)
                    .HasName("avtorizatsiya_pkey");

                entity.ToTable("avtorizatsiya");

                entity.HasIndex(e => e.Login)
                    .HasName("avtorizatsiya_login_key")
                    .IsUnique();

                entity.Property(e => e.IdAvtorizacii).HasColumnName("id_avtorizacii");

                entity.Property(e => e.Login)
                    .IsRequired()
                    .HasColumnName("login")
                    .HasMaxLength(50);

                entity.Property(e => e.Parol)
                    .IsRequired()
                    .HasColumnName("parol")
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<Gruz>(entity =>
            {
                entity.HasKey(e => e.IdGruza)
                    .HasName("gruz_pkey");

                entity.ToTable("gruz");

                entity.Property(e => e.IdGruza).HasColumnName("id_gruza");

                entity.Property(e => e.IdKategoriiGruza).HasColumnName("id_kategorii_gruza");

                entity.Property(e => e.Opisanie)
                    .HasColumnName("opisanie")
                    .HasMaxLength(255);

                entity.Property(e => e.Razmery)
                    .HasColumnName("razmery")
                    .HasMaxLength(50);

                entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasMaxLength(50);

                entity.Property(e => e.Ves)
                    .HasColumnName("ves")
                    .HasColumnType("numeric(10,2)");

                entity.HasOne(d => d.IdKategoriiGruzaNavigation)
                    .WithMany(p => p.Gruz)
                    .HasForeignKey(d => d.IdKategoriiGruza)
                    .HasConstraintName("gruz_id_kategorii_gruza_fkey");
            });

            modelBuilder.Entity<KategoriyaGruza>(entity =>
            {
                entity.HasKey(e => e.IdKategoriiGruza)
                    .HasName("kategoriya_gruza_pkey");

                entity.ToTable("kategoriya_gruza");

                entity.Property(e => e.IdKategoriiGruza).HasColumnName("id_kategorii_gruza");

                entity.Property(e => e.Naimenovanie)
                    .IsRequired()
                    .HasColumnName("naimenovanie")
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Marka>(entity =>
            {
                entity.HasKey(e => e.IdMarki)
                    .HasName("marka_pkey");

                entity.ToTable("marka");

                entity.Property(e => e.IdMarki).HasColumnName("id_marki");

                entity.Property(e => e.Naimenovanie)
                    .IsRequired()
                    .HasColumnName("naimenovanie")
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Marshrut>(entity =>
            {
                entity.HasKey(e => e.IdMarshruta)
                    .HasName("marshrut_pkey");

                entity.ToTable("marshrut");

                entity.Property(e => e.IdMarshruta).HasColumnName("id_marshruta");

                entity.Property(e => e.Adres)
                    .HasColumnName("adres")
                    .HasMaxLength(255);

                entity.Property(e => e.Dalnost).HasColumnName("dalnost");

                entity.Property(e => e.DataIVremya).HasColumnName("data_i_vremya");

                entity.Property(e => e.IdOplate).HasColumnName("id_oplate");

                entity.Property(e => e.Nazvanie)
                    .IsRequired()
                    .HasColumnName("nazvanie")
                    .HasMaxLength(100);

                entity.HasOne(d => d.IdOplateNavigation)
                    .WithMany(p => p.Marshrut)
                    .HasForeignKey(d => d.IdOplate)
                    .HasConstraintName("marshrut_id_oplate_fkey");
            });

            modelBuilder.Entity<Oplata>(entity =>
            {
                entity.HasKey(e => e.IdOplate)
                    .HasName("oplata_pkey");

                entity.ToTable("oplata");

                entity.Property(e => e.IdOplate).HasColumnName("id_oplate");

                entity.Property(e => e.Data)
                    .HasColumnName("data")
                    .HasColumnType("date");

                entity.Property(e => e.IdSposobaOplaty).HasColumnName("id_sposoba_oplaty");

                entity.Property(e => e.Summa)
                    .HasColumnName("summa")
                    .HasColumnType("numeric(10,2)");

                entity.HasOne(d => d.IdSposobaOplatyNavigation)
                    .WithMany(p => p.Oplata)
                    .HasForeignKey(d => d.IdSposobaOplaty)
                    .HasConstraintName("oplata_id_sposoba_oplaty_fkey");
            });

            modelBuilder.Entity<Pogruzka>(entity =>
            {
                entity.HasKey(e => e.IdPogruzki)
                    .HasName("pogruzka_pkey");

                entity.ToTable("pogruzka");

                entity.Property(e => e.IdPogruzki).HasColumnName("id_pogruzki");

                entity.Property(e => e.Adres)
                    .HasColumnName("adres")
                    .HasMaxLength(255);

                entity.Property(e => e.DataIVremya).HasColumnName("data_i_vremya");
            });

            modelBuilder.Entity<Polzovatel>(entity =>
            {
                entity.HasKey(e => e.IdPolzovatelya)
                    .HasName("polzovatel_pkey");

                entity.ToTable("polzovatel");

                entity.HasIndex(e => e.Email)
                    .HasName("polzovatel_email_key")
                    .IsUnique();

                entity.HasIndex(e => e.IdAvtorizacii)
                    .HasName("polzovatel_id_avtorizacii_key")
                    .IsUnique();

                entity.Property(e => e.IdPolzovatelya).HasColumnName("id_polzovatelya");

                entity.Property(e => e.DataRozhdeniya)
                    .HasColumnName("data_rozhdeniya")
                    .HasColumnType("date");

                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(100);

                entity.Property(e => e.Familiya)
                    .IsRequired()
                    .HasColumnName("familiya")
                    .HasMaxLength(50);

                entity.Property(e => e.IdAvtorizacii).HasColumnName("id_avtorizacii");

                entity.Property(e => e.IdTipaPolzovatelya).HasColumnName("id_tipa_polzovatelya");

                entity.Property(e => e.Imya)
                    .IsRequired()
                    .HasColumnName("imya")
                    .HasMaxLength(50);

                entity.Property(e => e.KontaktnyyTelefon)
                    .HasColumnName("kontaktnyy_telefon")
                    .HasMaxLength(20);

                entity.Property(e => e.Otchestvo)
                    .HasColumnName("otchestvo")
                    .HasMaxLength(50);

                entity.HasOne(d => d.IdAvtorizaciiNavigation)
                    .WithOne(p => p.Polzovatel)
                    .HasForeignKey<Polzovatel>(d => d.IdAvtorizacii)
                    .HasConstraintName("polzovatel_id_avtorizacii_fkey");

                entity.HasOne(d => d.IdTipaPolzovatelyaNavigation)
                    .WithMany(p => p.Polzovatel)
                    .HasForeignKey(d => d.IdTipaPolzovatelya)
                    .HasConstraintName("polzovatel_id_tipa_polzovatelya_fkey");
            });

            modelBuilder.Entity<Razgruzka>(entity =>
            {
                entity.HasKey(e => e.IdRazgruzki)
                    .HasName("razgruzka_pkey");

                entity.ToTable("razgruzka");

                entity.Property(e => e.IdRazgruzki).HasColumnName("id_razgruzki");

                entity.Property(e => e.Adres)
                    .HasColumnName("adres")
                    .HasMaxLength(255);

                entity.Property(e => e.DataIVremya).HasColumnName("data_i_vremya");
            });

            modelBuilder.Entity<Reys>(entity =>
            {
                entity.HasKey(e => e.IdReisa)
                    .HasName("reys_pkey");

                entity.ToTable("reys");

                entity.Property(e => e.IdReisa).HasColumnName("id_reisa");

                entity.Property(e => e.DataOtpravki)
                    .HasColumnName("data_otpravki")
                    .HasColumnType("date");

                entity.Property(e => e.DataVozvrashcheniya)
                    .HasColumnName("data_vozvrashcheniya")
                    .HasColumnType("date");

                entity.Property(e => e.IdMarshruta).HasColumnName("id_marshruta");

                entity.Property(e => e.IdSposobaOplaty).HasColumnName("id_sposoba_oplaty");

                entity.Property(e => e.IdTransportnogoSredstva).HasColumnName("id_transportnogo_sredstva");

                entity.HasOne(d => d.IdMarshrutaNavigation)
                    .WithMany(p => p.Reys)
                    .HasForeignKey(d => d.IdMarshruta)
                    .HasConstraintName("reys_id_marshruta_fkey");

                entity.HasOne(d => d.IdSposobaOplatyNavigation)
                    .WithMany(p => p.Reys)
                    .HasForeignKey(d => d.IdSposobaOplaty)
                    .HasConstraintName("reys_id_sposoba_oplaty_fkey");

                entity.HasOne(d => d.IdTransportnogoSredstvaNavigation)
                    .WithMany(p => p.Reys)
                    .HasForeignKey(d => d.IdTransportnogoSredstva)
                    .HasConstraintName("reys_id_transportnogo_sredstva_fkey");
            });

            modelBuilder.Entity<SposobOplaty>(entity =>
            {
                entity.HasKey(e => e.IdSposobaOplaty)
                    .HasName("sposob_oplaty_pkey");

                entity.ToTable("sposob_oplaty");

                entity.Property(e => e.IdSposobaOplaty).HasColumnName("id_sposoba_oplaty");

                entity.Property(e => e.Naimenovanie)
                    .IsRequired()
                    .HasColumnName("naimenovanie")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Status>(entity =>
            {
                entity.HasKey(e => e.IdStatusa)
                    .HasName("status_pkey");

                entity.ToTable("status");

                entity.Property(e => e.IdStatusa).HasColumnName("id_statusa");

                entity.Property(e => e.Naimenovanie)
                    .IsRequired()
                    .HasColumnName("naimenovanie")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<TipPolzovatelya>(entity =>
            {
                entity.HasKey(e => e.IdTipaPolzovatelya)
                    .HasName("tip_polzovatelya_pkey");

                entity.ToTable("tip_polzovatelya");

                entity.Property(e => e.IdTipaPolzovatelya).HasColumnName("id_tipa_polzovatelya");

                entity.Property(e => e.Naimenovanie)
                    .IsRequired()
                    .HasColumnName("naimenovanie")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<TipPricepa>(entity =>
            {
                entity.HasKey(e => e.IdTipaPricepa)
                    .HasName("tip_pricepa_pkey");

                entity.ToTable("tip_pricepa");

                entity.Property(e => e.IdTipaPricepa).HasColumnName("id_tipa_pricepa");

                entity.Property(e => e.Naimenovanie)
                    .IsRequired()
                    .HasColumnName("naimenovanie")
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<TransportnoeSredstvo>(entity =>
            {
                entity.HasKey(e => e.IdTransportnogoSredstva)
                    .HasName("transportnoe_sredstvo_pkey");

                entity.ToTable("transportnoe_sredstvo");

                entity.HasIndex(e => e.Gosznavato)
                    .HasName("transportnoe_sredstvo_gosznavato_key")
                    .IsUnique();

                entity.Property(e => e.IdTransportnogoSredstva).HasColumnName("id_transportnogo_sredstva");

                entity.Property(e => e.Gosznavato)
                    .HasColumnName("gosznavato")
                    .HasMaxLength(20);

                entity.Property(e => e.Gruzopodemnost)
                    .HasColumnName("gruzopodemnost")
                    .HasColumnType("numeric(10,2)");

                entity.Property(e => e.IdMarki).HasColumnName("id_marki");

                entity.Property(e => e.IdPolzovatelya).HasColumnName("id_polzovatelya");

                entity.Property(e => e.IdStatusa).HasColumnName("id_statusa");

                entity.Property(e => e.IdTipaPricepa).HasColumnName("id_tipa_pricepa");

                entity.Property(e => e.Model)
                    .HasColumnName("model")
                    .HasMaxLength(50);

                entity.HasOne(d => d.IdMarkiNavigation)
                    .WithMany(p => p.TransportnoeSredstvo)
                    .HasForeignKey(d => d.IdMarki)
                    .HasConstraintName("transportnoe_sredstvo_id_marki_fkey");

                entity.HasOne(d => d.IdPolzovatelyaNavigation)
                    .WithMany(p => p.TransportnoeSredstvo)
                    .HasForeignKey(d => d.IdPolzovatelya)
                    .HasConstraintName("transportnoe_sredstvo_id_polzovatelya_fkey");

                entity.HasOne(d => d.IdStatusaNavigation)
                    .WithMany(p => p.TransportnoeSredstvo)
                    .HasForeignKey(d => d.IdStatusa)
                    .HasConstraintName("transportnoe_sredstvo_id_statusa_fkey");

                entity.HasOne(d => d.IdTipaPricepaNavigation)
                    .WithMany(p => p.TransportnoeSredstvo)
                    .HasForeignKey(d => d.IdTipaPricepa)
                    .HasConstraintName("transportnoe_sredstvo_id_tipa_pricepa_fkey");
            });

            modelBuilder.Entity<TrassovyyList>(entity =>
            {
                entity.HasKey(e => e.IdTrassovogoLista)
                    .HasName("trassovyy_list_pkey");

                entity.ToTable("trassovyy_list");

                entity.HasIndex(e => e.NomerTrassovogoLista)
                    .HasName("trassovyy_list_nomer_trassovogo_lista_key")
                    .IsUnique();

                entity.Property(e => e.IdTrassovogoLista).HasColumnName("id_trassovogo_lista");

                entity.Property(e => e.DataSostavleniya)
                    .HasColumnName("data_sostavleniya")
                    .HasColumnType("date");

                entity.Property(e => e.IdGruza).HasColumnName("id_gruza");

                entity.Property(e => e.IdPogruzki).HasColumnName("id_pogruzki");

                entity.Property(e => e.IdRazgruzki).HasColumnName("id_razgruzki");

                entity.Property(e => e.IdTransportnogoSredstva).HasColumnName("id_transportnogo_sredstva");

                entity.Property(e => e.NomerTrassovogoLista)
                    .IsRequired()
                    .HasColumnName("nomer_trassovogo_lista")
                    .HasMaxLength(50);

                entity.HasOne(d => d.IdGruzaNavigation)
                    .WithMany(p => p.TrassovyyList)
                    .HasForeignKey(d => d.IdGruza)
                    .HasConstraintName("trassovyy_list_id_gruza_fkey");

                entity.HasOne(d => d.IdPogruzkiNavigation)
                    .WithMany(p => p.TrassovyyList)
                    .HasForeignKey(d => d.IdPogruzki)
                    .HasConstraintName("trassovyy_list_id_pogruzki_fkey");

                entity.HasOne(d => d.IdRazgruzkiNavigation)
                    .WithMany(p => p.TrassovyyList)
                    .HasForeignKey(d => d.IdRazgruzki)
                    .HasConstraintName("trassovyy_list_id_razgruzki_fkey");

                entity.HasOne(d => d.IdTransportnogoSredstvaNavigation)
                    .WithMany(p => p.TrassovyyList)
                    .HasForeignKey(d => d.IdTransportnogoSredstva)
                    .HasConstraintName("trassovyy_list_id_transportnogo_sredstva_fkey");
            });

            modelBuilder.Entity<VoditelskoeUdostoverenie>(entity =>
            {
                entity.HasKey(e => e.IdVoditelskogoUdostovereniya)
                    .HasName("voditelskoe_udostoverenie_pkey");

                entity.ToTable("voditelskoe_udostoverenie");

                entity.HasIndex(e => e.SeriyaINomer)
                    .HasName("voditelskoe_udostoverenie_seriya_i_nomer_key")
                    .IsUnique();

                entity.Property(e => e.IdVoditelskogoUdostovereniya).HasColumnName("id_voditelskogo_udostovereniya");

                entity.Property(e => e.DataOkonchaniyaSroka)
                    .HasColumnName("data_okonchaniya_sroka")
                    .HasColumnType("date");

                entity.Property(e => e.DataVydachi)
                    .HasColumnName("data_vydachi")
                    .HasColumnType("date");

                entity.Property(e => e.IdPolzovatelya).HasColumnName("id_polzovatelya");

                entity.Property(e => e.Kategoriya)
                    .HasColumnName("kategoriya")
                    .HasMaxLength(10);

                entity.Property(e => e.SeriyaINomer)
                    .IsRequired()
                    .HasColumnName("seriya_i_nomer")
                    .HasMaxLength(20);

                entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasMaxLength(20);

                entity.HasOne(d => d.IdPolzovatelyaNavigation)
                    .WithMany(p => p.VoditelskoeUdostoverenie)
                    .HasForeignKey(d => d.IdPolzovatelya)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("voditelskoe_udostoverenie_id_polzovatelya_fkey");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
