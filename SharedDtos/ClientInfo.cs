using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDtos
{
    public class ClientInfo
    {
        public int Id { get; set; }
        public string ClientId { get; set; }
        public string Ip { get; set; }
        public int Port { get; set; }
        public DateTime LastSeenUtc { get; set; }
        public int JobsCompleted { get; set; }
    }
}
