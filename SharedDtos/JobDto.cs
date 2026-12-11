using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDtos
{
    [Serializable]
    public class JobDto
    {
        public string JobId { get; set; }
        public string OwnerClientId { get; set; }
        public string DataBase64 { get; set; }
        public byte[] HashSha256 { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public bool Taken { get; set; }
    }
}
