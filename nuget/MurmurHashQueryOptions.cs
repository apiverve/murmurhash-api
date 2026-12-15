using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.MurmurHash
{
    /// <summary>
    /// Query options for the MurmurHash API
    /// </summary>
    public class MurmurHashQueryOptions
    {
        /// <summary>
        /// The text to hash
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// Seed value for the hash function, an unsigned 32-bit integer (0 to 4294967295)
        /// </summary>
        [JsonProperty("seed")]
        public int? Seed { get; set; }

        /// <summary>
        /// Hash variant: 32 (MurmurHash3_x86_32), 128 (MurmurHash3_x86_128) or 128x64 (MurmurHash3_x64_128, the 128-bit hash Python mmh3, Guava and Cassandra use). The reference names x86_32, x86_128 and x64_128 are accepted too
        /// </summary>
        [JsonProperty("variant")]
        public string Variant { get; set; }
    }
}
