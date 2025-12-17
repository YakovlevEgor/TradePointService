using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service
{
    public interface ISerializeDeserialize
    {
        public string Serialize(object input);
        public T Deserialize<T>(string input);
    }
}
