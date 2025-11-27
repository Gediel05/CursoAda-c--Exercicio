using System.Collections.Generic;
using AgendaApi.Models; 

namespace AgendaApi.Repositories
{
    public interface IAgendaRepository
    {
        IEnumerable<Contato> GetAll();
        Contato GetById(int id);
        Contato Create(Contato contato);
        bool Update(Contato contato);
        bool Delete(int id);
    }
}