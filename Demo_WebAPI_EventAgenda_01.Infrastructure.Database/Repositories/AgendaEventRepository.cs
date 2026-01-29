using Demo_WebAPI_EventAgenda_01.ApplicationCore.Interfaces;
using Demo_WebAPI_EventAgenda_01.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_WebAPI_EventAgenda_01.Infrastructure.Database.Repositories
{
public class AgendaEventRepository : ApplicationCore.Interfaces.IAgendaEventRepository
    {
        public bool Delete(long id)
        {
            throw new NotImplementedException();
        }

        public AgendaEvent GetById(long id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<AgendaEvent> GetMany(int offset, int limit)
        {
            throw new NotImplementedException();
        }

        public AgendaEvent Insert(AgendaEvent data)
        {
            throw new NotImplementedException();
        }

        public AgendaEvent Update(long id, AgendaEvent data)
        {
            throw new NotImplementedException();
        }
    }
}
