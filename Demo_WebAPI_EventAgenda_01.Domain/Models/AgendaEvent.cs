using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_WebAPI_EventAgenda_01.Domain.Models
{
    public class AgendaEvent
    {

        // Propriétés
        public long Id { get; private set; }
        public string Name { get; private set; }
        public string? Location { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime? EndDate { get; private set; }
        public EventCategory Category { get; private set; }


        /* Constructeur  Vide --> Nécessaire pour EntityFramework*/

        public AgendaEvent() { }

        public AgendaEvent(long id, string name, string? location, DateTime startDate, DateTime? endDate, EventCategory category)
        {

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException("Le nom de l'évènement doit contenir au moins 1 caractère", nameof(name));


            if (endDate is not null && endDate < startDate)
                throw new ArgumentNullException("Les dates de l'évènement sont invalides");


            Name = name;
            Location = location;
            StartDate = startDate;
            EndDate = endDate;
            Category = category;
        }
    }
}
