using Business_Logic_Layer.DTO_s.PgDto_s;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Logic_Layer.Interface
{
    public interface IPgServices
    {
        Task<IEnumerable<PgResponceDto>> GetPgResponces();
        Task<PgResponceDto> CreatePgAsync (PgResponceDto pgResponce);
    }
}
