namespace MyBlazorApp.Services
{
    public class ApiService
    {
        private readonly string _baseUrl;

        public ApiService(string baseUrl)
        {
            _baseUrl = baseUrl;
        }

        public string GetApiUrl()
        {
            return _baseUrl;
        }
    }
}

