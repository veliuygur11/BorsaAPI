using DataAccessLayer;
using EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class UserBL
    {
        UserDAL userdal = new UserDAL();

        public Task register(User user)
        {
            return userdal.Register(user);
        }
        public Task<int> login(MauiLogin login)
        {
            return userdal.Login(login);
        }
    }
}
