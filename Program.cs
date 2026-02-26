// See https://aka.ms/new-console-template for more information
using AuditoriaPc__MVP_;
using Newtonsoft.Json;
using static AuditoriaPc__MVP_.Payload;


var payload = new SnapshotPayload
{
    MachineName = Environment.MachineName,
    Ram = Ram.GetRam(),
    Disks = Disk.GetDisks()
};

File.WriteAllText("arquivo2.json", JsonConvert.SerializeObject(payload, Formatting.Indented));
Console.WriteLine("Snapshot salvo.");

