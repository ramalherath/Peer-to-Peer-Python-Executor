using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Client_Desktop
{
    public static class NetworkUtils
    {

        public static string GetLocalIPAddress()
        {
            try
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;

                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

                    var ipProps = ni.GetIPProperties();
                    var addrs = ipProps.UnicastAddresses
                        .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a.Address))
                        .Select(a => a.Address.ToString());

                    foreach (var ip in addrs)
                    {

                        if (ip.StartsWith("169.254.")) continue;

                        if (ip == "0.0.0.0") continue;
                        return ip;
                    }
                }
            }
            catch
            {

            }

            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                var addr = host.AddressList.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
                if (addr != null) return addr.ToString();
            }
            catch { }

            return "127.0.0.1";
        }

        public static string GetLocalIPAddressForInterface(string interfaceName)
        {
            try
            {
                var ni = NetworkInterface.GetAllNetworkInterfaces()
                        .FirstOrDefault(n => string.Equals(n.Name, interfaceName, StringComparison.OrdinalIgnoreCase)
                                             || string.Equals(n.Description, interfaceName, StringComparison.OrdinalIgnoreCase));
                if (ni != null && ni.OperationalStatus == OperationalStatus.Up)
                {
                    var addrs = ni.GetIPProperties().UnicastAddresses
                        .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                        .Select(a => a.Address.ToString());

                    var ip = addrs.FirstOrDefault(a => !a.StartsWith("169.254.") && a != "0.0.0.0");
                    if (!string.IsNullOrEmpty(ip)) return ip;
                }
            }
            catch { }
            return GetLocalIPAddress();
        }
    }
}
