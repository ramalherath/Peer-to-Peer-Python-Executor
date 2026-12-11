using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client_Desktop
{
    public static class TextEncodingUtils
    {
        public static string StringToBase64(string text) => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(text));
        public static string Base64ToString(string base64) => System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(base64));
    }

}
