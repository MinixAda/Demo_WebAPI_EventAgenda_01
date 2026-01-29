using Demo_WebAPI_EventAgenda_01.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_WebAPI_AgendaEvent_01.Infrastructure.Database
{

    // Configuration de la DB pour Entity Framework Core (EFCore)
public class AppDbContext : DbContext
    {

        // ensemble des tables 
        public DbSet<AgendaEvent> AgendaEvents { get; set; }

        public DbSet <EventCategory> EventCategories { get; set; }




    }
}
