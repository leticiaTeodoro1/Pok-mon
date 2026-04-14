using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using Newtonsoft.Json;

namespace Pokémon
{
    public class DTO
    {
        public class Pokemon
        {
            internal IEnumerable<object> tipo;

            [JsonProperty("name")]
            public string nome { get; set; }

            [JsonProperty("height")]
            public int altura { get; set; }

            [JsonProperty("weight")]
            public int peso { get; set; }

            [JsonProperty("types")]
            public List<TipoSlot> tipos { get; set; }
        }

        public class TipoSlot
        {
            [JsonProperty("type")]
            public TipoInfo tipo { get; set; }
        }

        public class TipoInfo
        {
            [JsonProperty("name")]
            public string nome { get; set; }
        }
    }
}




