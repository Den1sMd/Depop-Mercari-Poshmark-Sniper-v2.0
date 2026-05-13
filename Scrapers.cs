using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DepopBot
{
    public static class Scrapers
    {
        private static readonly Random _rng = new Random();

        private static BrowserNewContextOptions GetStealthOptions() => new BrowserNewContextOptions
        {
            UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36",
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
            DeviceScaleFactor = 1,
            HasTouch = false,
            Locale = "fr-FR",
            TimezoneId = "Europe/Paris"
        };

        public static async Task RunMercari(IBrowser browser, SearchTarget target)
        {
            var sentIds = new HashSet<string>();
            var context = await browser.NewContextAsync(GetStealthOptions());
            var page = await context.NewPageAsync();

            while (true)
            {
                try
                {
                    var response = await page.GotoAsync(target.Url, new() { WaitUntil = WaitUntilState.DOMContentLoaded, Timeout = 30000 });
                    if (response?.Status == 403 || response?.Status == 429)
                    {
                        Console.WriteLine($"[!] Mercari Block ({response.Status}). Pause 5min...");
                        await Task.Delay(300000);
                        continue;
                    }

                    await page.WaitForSelectorAsync("[data-testid='ItemContainer']", new() { Timeout = 10000 });
                    var cards = await page.Locator("[data-testid='ItemContainer']").AllAsync();

                    foreach (var card in cards.Take(12))
                    {
                        string itemId = await card.GetAttributeAsync("data-productid");
                        if (string.IsNullOrEmpty(itemId) || sentIds.Contains(itemId)) continue;

                        string title = await card.Locator("[data-testid='ItemName']").InnerTextAsync();
                        string price = await card.Locator("[data-testid='ProductThumbItemPrice']").InnerTextAsync();
                        string img = await card.Locator("img").First.GetAttributeAsync("src") ?? "";

                        await DiscordService.SendNotification(target.WebhookUrl, title, price, "Mercari", img, $"https://www.mercari.com/us/item/{itemId}/");
                        sentIds.Add(itemId);

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"[{target.TargetName}] HIT MERCARI: {title}");
                        Console.ResetColor();
                    }
                }
                catch {  }
                await Task.Delay(_rng.Next(20000, 35000));
            }
        }

        
        public static async Task RunPoshmark(IBrowser browser, SearchTarget target)
        {
            var sentIds = new HashSet<string>();
            var context = await browser.NewContextAsync(GetStealthOptions());
            var page = await context.NewPageAsync();

            while (true)
            {
                try
                {
                    var response = await page.GotoAsync(target.Url, new() { WaitUntil = WaitUntilState.DOMContentLoaded, Timeout = 25000 });
                    if (response?.Status == 403) { await Task.Delay(120000); continue; }

                    await page.WaitForSelectorAsync(".card--small", new() { Timeout = 10000 });
                    var cards = await page.Locator(".card--small").AllAsync();

                    foreach (var card in cards.Take(8))
                    {
                        var linkElement = card.Locator("a.tile__title");
                        string listingId = await linkElement.GetAttributeAsync("data-et-prop-listing_id");

                        if (string.IsNullOrEmpty(listingId) || sentIds.Contains(listingId)) continue;

                        string title = (await linkElement.InnerTextAsync()).Trim();
                        string price = (await card.Locator(".p--t--1.fw--bold").InnerTextAsync()).Trim();
                        string img = await card.Locator("img").First.GetAttributeAsync("src") ?? "";
                        string fullUrl = "https://poshmark.com" + await linkElement.GetAttributeAsync("href");

                        await DiscordService.SendNotification(target.WebhookUrl, title, price, "Poshmark", img, fullUrl);
                        sentIds.Add(listingId);

                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine($"[{target.TargetName}] SNIPED POSHMARK: {title}");
                        Console.ResetColor();
                    }
                }
                catch { if (page.IsClosed) page = await context.NewPageAsync(); }
                await Task.Delay(_rng.Next(20000, 30000));
            }
        }

        
        public static async Task RunDepop(IBrowser browser, SearchTarget target)
        {
            var sentIds = new HashSet<string>();
            var context = await browser.NewContextAsync(GetStealthOptions());
            var page = await context.NewPageAsync();

            while (true)
            {
                try
                {
                    
                    var response = await page.GotoAsync(target.Url, new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });

                    if (response != null && response.Status == 403)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[!] DEPOP 403. Pause 15min sur {target.TargetName}...");
                        Console.ResetColor();
                        await Task.Delay(900000);
                        continue;
                    }

                    await page.WaitForSelectorAsync("a[href*='/products/']", new() { Timeout = 15000 });
                    var links = (await page.Locator("a[href*='/products/']").EvaluateAllAsync<string[]>("nodes => nodes.map(n => n.href)"))
                                .Distinct().Take(5).ToList();

                    foreach (var url in links)
                    {
                        if (sentIds.Contains(url)) continue;

                        
                        await Task.Delay(_rng.Next(4000, 8000));

                        try
                        {
                            await page.GotoAsync(url, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
                            string content = await page.ContentAsync();
                            var match = System.Text.RegularExpressions.Regex.Match(content, @"(\\{0,1}""@type\\{0,1}"":\\{0,1}""Product\\{0,1}"".*?)\}\}");

                            if (match.Success)
                            {
                                string cleanJson = match.Value.Replace("\\\"", "\"").Replace("\\\\", "\\");
                                if (!cleanJson.StartsWith("{")) cleanJson = "{" + cleanJson;
                                var json = JObject.Parse(cleanJson);

                                string title = json["name"]?.ToString() ?? "Produit Depop";
                                string price = json["offers"]?["price"]?.ToString() ?? "??";
                                string currency = json["offers"]?["priceCurrency"]?.ToString() ?? "€";
                                string img = json["image"] is JArray arr ? arr.First.ToString() : json["image"]?.ToString() ?? "";

                                await DiscordService.SendNotification(target.WebhookUrl, title, $"{price}{currency}", "Depop", img, url);
                                sentIds.Add(url);

                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine($"[{target.TargetName}] HIT DEPOP: {title}");
                                Console.ResetColor();
                            }
                        }
                        catch {  }
                    }
                }
                catch (Exception ex) { Console.WriteLine($"[!] Erreur Depop Cycle: {ex.Message.Substring(0, Math.Min(30, ex.Message.Length))}"); }

                
                await Task.Delay(_rng.Next(45000, 70000));
            }
        }
    }
}