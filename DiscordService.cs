using Newtonsoft.Json;
using System.Text;

public static class DiscordService
{
    public static async Task SendNotification(string webhook, string title, string price, string platform, string img, string url)
    {
        try
        {
            using var client = new HttpClient();
            var embed = new
            {
                title = platform.ToUpper(),
                url = url,
                description = $"**{title}**\n💰 **Prix : {price}**",
                color = 3066993,
                image = new { url = img },
                footer = new { text = "Multi Site Sniper" },
                timestamp = DateTime.UtcNow
            };
            var json = JsonConvert.SerializeObject(new { embeds = new[] { embed } });
            await client.PostAsync(webhook, new StringContent(json, Encoding.UTF8, "application/json"));
        }
        catch (Exception ex) { Console.WriteLine($"[!] Erreur Discord: {ex.Message}"); }
    }
}