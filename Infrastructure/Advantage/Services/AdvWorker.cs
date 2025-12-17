using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Advantage.Services
{
    public class AdvWorker
    {
        private HttpClient _httpClient;
        public AdvWorker()
        {
            _httpClient = new HttpClient();
            
        }
    }
}
