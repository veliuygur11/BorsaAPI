using EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class UserDAL
    {
        HisseDbContext db = new HisseDbContext();
        public async Task Register(User kullanıcı)
        {
            var kontrol = db.Users.Where(M => M.Username == kullanıcı.Username || M.Mail==kullanıcı.Mail).FirstOrDefault();
            if (kontrol==null)
            {
                db.Users.Add(kullanıcı);
                db.SaveChanges();
            }
            else
            {

            }
           
           
        }
        public async Task<int> Login(MauiLogin login)
        {
          var cevap=  db.Users.Where(m => m.Username == login.Username && m.Password == login.Password).FirstOrDefault();
            if (cevap!=null)
            {
                return cevap.UserId;
            }
            else
            {
                return -1;
            }
        }
    }
}
