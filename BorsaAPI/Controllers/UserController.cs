using BusinessLayer;
using EntityLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime;

namespace BorsaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        UserBL userbl = new UserBL();

        [HttpPost("kayıt")]
        public ActionResult kayıt([FromBody]  User user)
        {
            var yenisifre = Sha256converter.ComputeSha256Hash(user.Password);
            user.Password = yenisifre;
            var kayıt = userbl.register(user);
            return Ok(kayıt);
        }
        [HttpPost("loginislem")]
        public ActionResult Login([FromBody]  MauiLogin user)
        {
            var yenisifre = Sha256converter.ComputeSha256Hash(user.Password);
            user.Password = yenisifre;
            var kayıt = userbl.login(user);
            return Ok(kayıt);
        }
    }
}
