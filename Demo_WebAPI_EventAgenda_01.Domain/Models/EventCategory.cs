using System;
using System.Collections.Generic;
using System.Text;

// Clean architecture

namespace Demo_WebAPI_EventAgenda_01.Domain.Models
{
    public class EventCategory
    {
        // Propriétés
        public long Id { get; private set; }

        public string Name { get; private set; }

        /* Constructeur  Vide --> Nécessaire pour EntityFramework*/
        public EventCategory() { }

        // Paramètres --> avec validation
        public EventCategory(string name)

        {

            if (name.Trim().Length < 3) throw new ArgumentException("Nom de la catégorie doit contenir au mois 3 caractères");

            Name = name.Trim();

        }




    }
}
