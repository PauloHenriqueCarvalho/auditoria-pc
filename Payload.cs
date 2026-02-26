using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AuditoriaPc__MVP_.Disk;
using static AuditoriaPc__MVP_.Ram;

namespace AuditoriaPc__MVP_
{
    public class Payload
    {
        public class SnapshotPayload
        {
            public string MachineName { get; set; }
            public List<RamInfo> Ram { get; set; }
            public List<DiskInfo> Disks { get; set; }
        }
    }
}
