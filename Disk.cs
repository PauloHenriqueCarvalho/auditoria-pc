using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace AuditoriaPc__MVP_
{
    public static class Disk
    {
        public class DiskInfo
        {
            public string Model { get; set; }
            public string Serial { get; set; }
        }

        public static List<DiskInfo> GetDisks()
        {
            var list = new List<DiskInfo>();

            using (var searcher = new ManagementObjectSearcher("SELECT Model, SerialNumber FROM Win32_DiskDrive"))
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    var model = obj.Properties["Model"]?.Value?.ToString();
                    var serial = obj.Properties["SerialNumber"]?.Value?.ToString()?.Trim();

                    list.Add(new DiskInfo
                    {
                        Model = model,
                        Serial = serial
                    });
                }
            }

            return list;
        }
    }
}
