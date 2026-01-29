using Demo_WebAPI_EventAgenda_01.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_WebAPI_EventAgenda_01.ApplicationCore.Interfaces
{
    public interface IAgendaEventRepository
    {

        //CRUD

        AgendaEvent GetById(long id);

        IEnumerable<AgendaEvent> GetMany(int offset, int limit);



        AgendaEvent Insert(AgendaEvent data);
        AgendaEvent Update(long id, AgendaEvent data);
        bool Delete(long id);




    }
}
