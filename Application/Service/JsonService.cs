using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Application.Service
{
    public class JSONService : ISerializeDeserialize
    {
        private readonly ILogger<JSONService> logger;
        static readonly JsonSerializerSettings _jsonSettings = new()
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            Formatting = Formatting.Indented
        };
        public JSONService(ILogger<JSONService> logger)
        {
            this.logger = logger;
            this.logger.LogDebug($"{nameof(JSONService)} init");
        }
        public string Serialize(object input)
        {
            try
            {
                return JsonConvert.SerializeObject(input, _jsonSettings);
            }
            catch (Exception e)
            {
                logger.LogError($@"Результат получен но
		при формировании json произошло:{e.Message}/{e.GetBaseException().Message}");
                return null;
            }
        }

        public T Deserialize<T>(string input)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(input, _jsonSettings);
            }
            catch (Exception e)
            {
                logger.LogError($@"Результат получен но
		при формировании json произошло:{e.Message}/{e.GetBaseException().Message}");
                return default;
            }
        }
    }
}
