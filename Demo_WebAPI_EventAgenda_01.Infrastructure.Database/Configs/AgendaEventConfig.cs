using Demo_WebAPI_EventAgenda_01.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_WebAPI_AgendaEvent_01.Infrastructure.Database.Configs
{
    public class AgendaEventConfig : IEntityTypeConfiguration<AgendaEvent>
    {
        public void Configure(EntityTypeBuilder<AgendaEvent> builder)
        {
            // Tables
            builder.ToTable("Agenda_Events");

            // Clef primaire
            builder.HasKey(ae => ae.Id)
               .HasName("PK_Agenda_Events")
               .IsClustered();

            // Colonnes
            builder.Property(ae => ae.Id)
                 .ValueGeneratedOnAdd();

            builder.Property(ae => ae.Name)
                .HasMaxLength(500)
                .IsUnicode() //==> NVARCHAR
                .IsRequired();

            builder.Property(ae => ae.Location)
                .HasMaxLength(200)
                .IsUnicode()
                .IsRequired(false);

            builder.Property(ae => ae.StartDate)
             .HasColumnName("Start_Date")
             .HasColumnType("DATETIME2")
             .IsRequired();

            builder.Property(ae => ae.EndDate)
              .HasColumnName("End_Date")
              .HasColumnType("DATETIME2")
              .IsRequired(false);

            //Index
            builder.HasIndex(ae => new { ae.Name, ae.Location, ae.StartDate })
              .IsUnique()
              .HasDatabaseName("IDX_Agenda_Events__Name_Loc_Date");

            // Relations
            // Clef étrangère
            builder.HasOne(ae => ae.Category) // Lien "AE--> C"
            .WithMany()   // Lien "C--> AE"         
            .HasForeignKey("Category_Id")
            .HasConstraintName("FK_Agenda_Events__Categories")
            .IsRequired();



        }
    }
}
