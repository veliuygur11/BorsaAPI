
using DataAccessLayer;
using EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class HisseBL
    {
        HisseDal hissedal = new HisseDal();

        public List<Hisse> listeler(int pageNumber, int pageSize = 20)
        {
            return hissedal.GetListPaged(pageNumber, pageSize);
        }
        public List<Hisse> getSymbol(string hisseisim)
        {
            return hissedal.getSymbol(hisseisim);
        }
        public List<Hisse> getname(string hisseisim)
        {
            return hissedal.getName(hisseisim);
        }
    }
}
