using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service
{
    public class HttpWorker<T> : AHttpWorker<T>  where T : class
    {
        public HttpWorker(Uri url) : base(url)
        {
        }
        public override T GetData<T>()
        {
            try
            {
                using (Stream s = _httpClient.GetStreamAsync(_baseUrl).Result)
                using (StreamReader sr = new StreamReader(s))
                using (JsonReader reader = new JsonTextReader(sr))
                {
                    JsonSerializer serializer = new();
                    var result = serializer.Deserialize<T>(reader);
                    return result;
                }
                ;
            }
            catch (Exception e)
            {
                return default(T);
            }
        }

        public override T PostData<T>()
        {
            var jsonResult = _httpClient.PostAsync(_baseUrl, null).Result;
            var result = jsonResult.Content.ReadFromJsonAsync<T>().Result;
            return result;
        }
    }
}
