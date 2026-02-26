using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static AuditoriaPc__MVP_.Payload;

namespace AuditoriaPc__MVP_
{
    public static class API
    {
        public static async Task SendAsync(SnapshotPayload payload)
        {
            using var client = new HttpClient();

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://sua-api/snapshot", content);

            Console.WriteLine(response.StatusCode);
        }
    }
}
