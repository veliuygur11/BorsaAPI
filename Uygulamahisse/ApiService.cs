using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using EntityLayer;

namespace Uygulamahisse
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://2gxcm9km-7179.euw.devtunnels.ms/"); // Base URL of your API
        }

        public async Task RegisterUserAsync(User user)
        {
            var json = JsonSerializer.Serialize(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/User/kayıt", content);

            if (response.IsSuccessStatusCode)
            {
                await response.Content.ReadAsStringAsync();
            }
            else
            {

            }
        }
        public async Task<string> LoginUserasync(MauiLogin input)
        {
            // Kullanıcı objesini JSON'a çeviririz
            var json = JsonSerializer.Serialize(input);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // API'ye POST isteği gönder
            var response = await _httpClient.PostAsync("/api/User/loginislem", content);

            // Başarılıysa, yanıtı döneriz
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else
            {
                return "-1";
            }
        }
        public async Task<List<Hisse>> getlistBorsa(int pageNumber = 1, int pageSize = 20)
        {
            // API'ye Get isteği gönder, pageNumber ve pageSize query parametreleri olarak ekleniyor
            var response = await _httpClient.GetAsync($"/api/Borsa/GetListBorsa?pageNumber={pageNumber}&pageSize={pageSize}");

            var result = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase, // JSON'daki küçük harfli anahtarlarla uyumlu
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull // Null değerleri göz ardı et
            };

            var userList = JsonSerializer.Deserialize<List<Hisse>>(result, options);

            if (userList == null)
            {
                throw new Exception("Deserialization failed or users list is empty.");
            }

            return userList;
        }
        public async Task<string> KullanıcıSorgu(int userid)
        {
            // Kullanıcı objesini JSON'a çeviririz
            var json = JsonSerializer.Serialize(userid);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // API'ye POST isteği gönder
            var response = await _httpClient.PostAsync("/api/Abonelik/sorgu", content);

            // Başarılıysa, yanıtı döneriz
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else
            {
                return "-1";
            }
        }
        public async Task<string> KullanıcıKayıtA(AktifAbone abone)
        {
            // Kullanıcı objesini JSON'a çeviririz
            var json = JsonSerializer.Serialize(abone);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // API'ye POST isteği gönder
            var response = await _httpClient.PostAsync("/api/Abonelik/Abonekayıt", content);

            // Başarılıysa, yanıtı döneriz
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else
            {
                return "-1";
            }
        }
    }
}
