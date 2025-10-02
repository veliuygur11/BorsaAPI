using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BorsaApi;
using YahooFinanceApi;
using System.Text.Json;
using System.Globalization;
using Newtonsoft.Json.Linq;
using BusinessLayer;
namespace BorsaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorsaController : ControllerBase
    {
        HisseBL hissebl = new HisseBL();
        [HttpGet("GetListBorsa")]
        public async Task<IActionResult> GetListBorsa(int pageNumber, int pageSize = 20)
        {
            var liste = hissebl.listeler(pageNumber, pageSize);
            return Ok(liste);
        }
        [HttpPost("hissearamasymbol")]
        public ActionResult hissearamasymbol(string hisseisim)
        {
            var sonuc = hissebl.getSymbol(hisseisim);
            return Ok(sonuc);
        }
        [HttpPost("hissearamaisim")]
        public ActionResult hissearamaisim(string hisseisim)
        {
            var sonuc = hissebl.getname(hisseisim);
            return Ok(sonuc);
        }
    }
}
