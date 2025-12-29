using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service
{
    public abstract class AHttpWorker<T> where T : class
    {
        protected readonly Uri _baseUrl;
        protected HttpClient _httpClient;
        protected AHttpWorker(Uri url)
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = url;
            _httpClient.Timeout = TimeSpan.FromMinutes(10);
            _baseUrl = url;
        }
        public abstract T GetData<T> ();
        public abstract T PostData<T> ();
    }
}
