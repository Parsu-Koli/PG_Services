using Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Repository.Interface
{
    public interface IPgRepositoy
    {
        Task<IEnumerable<Pg>> GetAllPgsAsync();
        Task<Pg> GetPgByIdAsync(int id);
        Task<Pg> AddPgAsync(Pg pg);
        Task<Pg> UpdatePgAsync(Pg pg);
        Task<bool> DeletePgAsync(int id);

    }
}
