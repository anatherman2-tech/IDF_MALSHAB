using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IDF_MALSHAB;

namespace Service
{
    public interface IMalshabIdfService
    {
        //cities========================
        public Task<CitiesList> GetAllCities();
        public Task<int> DeleteOneCities(int id);
        public Task<int> UpdateOnCities(Cities city);
        public Task<int> InsertOnCities(Cities city);

    }
}
