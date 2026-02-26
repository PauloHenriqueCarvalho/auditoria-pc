using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace AuditoriaPc__MVP_
{

    public static class Ram
    {
        public class RamInfo
        {
            public string Slot { get; set; }
            public ulong Capacity { get; set; }
            public string Serial { get; set; }
        }

        public static List<RamInfo> GetRam()
        {
            var list = new List<RamInfo>();

            using (var searcher = new ManagementObjectSearcher("SELECT BankLabel, Capacity, SerialNumber, DeviceLocator, Tag FROM Win32_PhysicalMemory"))
            {
                foreach (var obj in searcher.Get())
                {
                    list.Add(new RamInfo
                    {
                        Slot = obj["BankLabel"]?.ToString(),
                        Capacity = (ulong)(obj["Capacity"] ?? 0),
                        Serial = obj["SerialNumber"]?.ToString()?.Trim()
                    });
                }
            }

            return list;
        }

    }
}
