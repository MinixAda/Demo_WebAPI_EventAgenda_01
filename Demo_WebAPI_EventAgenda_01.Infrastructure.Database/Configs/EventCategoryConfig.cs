using Demo_WebAPI_EventAgenda_01.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_WebAPI_AgendaEvent_01.Infrastructure.Database.Configs
{
    public class EventCategoryConfig : IEntityTypeConfiguration<EventCategory>
    {
        public void Configure(EntityTypeBuilder<EventCategory> builder)
        {




            // Tables
            builder.ToTable("Event_Category");

            // Clef

            builder.HasKey(ec => ec.Id)
            .HasName("PK_Event_Catgegories")
            .IsClustered();




            // Colonnes

            builder.Property(ec => ec.Id)

                .ValueGeneratedOnAdd();

            builder.Property(ec => ec.Name)
                .HasMaxLength(50)
                .IsRequired();

            //Index
            builder.HasIndex(ec => ec.Name)
                .IsUnique()
                .HasDatabaseName("IDX_Event_Catgories__Name");
         

        }
    }
}
