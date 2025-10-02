using EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
namespace DataAccessLayer
{
    public class HisseDal
    {
        HisseDbContext db = new HisseDbContext();
        public List<Hisse> GetListPaged(int pageNumber, int pageSize = 20)
        {
            var liste = db.Hisses
                          .OrderBy(h => h.HisseId)
                          .Skip((pageNumber - 1) * pageSize)
                          .Take(pageSize)
                          .ToList();
            return liste;
        }
        public List<Hisse> getSymbol(string hisseisim)
        {
            var liste = db.Hisses.Where(m=>m.Symbol.Contains(hisseisim)).ToList();
            return liste;
        }
        public List<Hisse> getName(string hisseisim)
        {
            var liste = db.Hisses.Where(m => m.Name.Contains(hisseisim)).ToList();
            return liste;
        }
    }
}
