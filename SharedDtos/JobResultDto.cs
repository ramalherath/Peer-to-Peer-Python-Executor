using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDtos
{
    [Serializable]
    public class JobResultDto
    {
        public string JobId { get; set; }
        public string FromClientId { get; set; }
        public string ResultText { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public string ResultBase64 { get; set; }
    }
}
