using Demo_WebAPI_AgendaEvent_01.Infrastructure.Database.Configs;
using Demo_WebAPI_EventAgenda_01.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Demo_WebAPI_AgendaEvent_01.Infrastructure.Database
{

    // Configuration de la DB pour Entity Framework Core (EFCore)
public class AppDbContext : DbContext
    {

        // Ensemble des tables 
        public DbSet<AgendaEvent> AgendaEvents { get; set; }

        public DbSet <EventCategory> EventCategories { get; set; }

        // Défnition du constructeur qui sera utilisé par l'injecttion de la dépendance
        public AppDbContext(DbContextOptions options): base(options) { }



        // Appliquer la configuration qui est dans les classes : AgendaEventConfig.cs et EventCategoryConfig.cs
        // Chargement des classes qui implémentent "IEntityTypeConfiguration<>"
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {/*
          * Ajout de toutes les configs à l'artisanale
            modelBuilder.ApplyConfiguration(new AgendaEventConfig());
            modelBuilder.ApplyConfiguration(new EventCategoryConfig()); */

            // Ajout automatique de toutes les configs de l'assembly courante --> package
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


        }

    }
}
