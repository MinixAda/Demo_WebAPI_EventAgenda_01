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






        }
    }
}
