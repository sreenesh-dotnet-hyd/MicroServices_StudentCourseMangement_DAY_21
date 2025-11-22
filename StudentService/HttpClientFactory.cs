using CourseService.Models.DTO;

namespace StudentService
{
    public class HttpClientFactory
    {
        private readonly HttpClient _httpClient;
        public HttpClientFactory(HttpClient httpClient)
        {
            _httpClient=httpClient;
        }

        public async Task<Course?> CheckIfCourseExists(int? id)
        {
            try
            {
                var res = await _httpClient.GetAsync($"/api/Course/{id}");
                Console.WriteLine(res);
             
                if (res.StatusCode==System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }

                res.EnsureSuccessStatusCode();
             return await res.Content.ReadFromJsonAsync<Course>();
                
            }
            catch (Exception ex) {
                throw ex;
            }
           
        }

    }
}
