using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;
using DepopBot;

class Program
{
    
    private static Dictionary<int, (string Name, string Url)> _webhookRegistry = new();

    public static async Task Main()
    {
        SetupConsole();

        
        RegisterWebhooks();

        if (_webhookRegistry.Count == 0)
        {
            Console.WriteLine("[!] Aucun webhook enregistré. Fermeture...");
            return;
        }

        
        var targets = ConfigureSearches();

        if (targets.Count == 0)
        {
            Console.WriteLine("[!] Aucune recherche configurée. Fermeture...");
            return;
        }

        
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
            Args = new[] {
        "--disable-blink-features=AutomationControlled",
        "--no-sandbox",
        "--use-gl=desktop"
    }
        });

        Console.Clear();
        Console.WriteLine("(Ne pas fermer cette fenêtre)");
        Console.WriteLine("=================================================");

        
        var tasks = targets.Select(t => t.Type switch
        {
            Platform.Mercari => Scrapers.RunMercari(browser, t),
            Platform.Poshmark => Scrapers.RunPoshmark(browser, t),
            Platform.Depop => Scrapers.RunDepop(browser, t),
            _ => throw new ArgumentException("Plateforme non reconnue")
        });

        
        await Task.WhenAll(tasks);
    }

    private static void SetupConsole()
    {
        Console.Title = "SNIPER v2.0";
        Console.Clear();
        Console.WriteLine("=================================================");
        Console.WriteLine("                SNIPER v2.0                  ");
        Console.WriteLine("=================================================");
    }

    private static void RegisterWebhooks()
    {
        Console.WriteLine("\n[ÉTAPE 1] ENREGISTREMENT DES WEBHOOKS");
        while (true)
        {
            int currentId = _webhookRegistry.Count + 1;
            Console.Write($"\nNom du Webhook n°{currentId} (ou 'FINI' pour passer) : ");
            string name = Console.ReadLine()?.Trim();

            if (string.Equals(name, "FINI", StringComparison.OrdinalIgnoreCase)) break;
            if (string.IsNullOrEmpty(name)) continue;

            Console.Write($"URL Discord Webhook pour '{name}' : ");
            string urlWb = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(urlWb) && urlWb.StartsWith("http"))
            {
                _webhookRegistry.Add(currentId, (name, urlWb));
                Console.WriteLine($"[✔] Canal '{name}' enregistré.");
            }
            else
            {
                Console.WriteLine("[!] URL invalide.");
            }
        }
    }

    private static List<SearchTarget> ConfigureSearches()
    {
        List<SearchTarget> targets = new();
        Console.WriteLine("\n[ÉTAPE 2] CONFIGURATION DES RECHERCHES");

        while (true)
        {
            Console.WriteLine($"\nEntrez l'URL de recherche (Mercari/Depop/Poshmark) ou 'GO' pour lancer :");
            string url = Console.ReadLine()?.Trim();

            if (string.Equals(url, "GO", StringComparison.OrdinalIgnoreCase)) break;
            if (string.IsNullOrEmpty(url)) continue;

            
            Platform plat;
            if (url.Contains("mercari.com")) plat = Platform.Mercari;
            else if (url.Contains("poshmark.com")) plat = Platform.Poshmark;
            else if (url.Contains("depop.com")) plat = Platform.Depop;
            else
            {
                Console.WriteLine("[!] Plateforme inconnue. (Utilisez une URL Mercari, Poshmark ou Depop)");
                continue;
            }

            
            Console.WriteLine("\nVers quel canal envoyer cette recherche ?");
            foreach (var entry in _webhookRegistry)
                Console.WriteLine($"{entry.Key} : {entry.Value.Name}");

            Console.Write("Votre choix (ID) : ");
            if (int.TryParse(Console.ReadLine(), out int choice) && _webhookRegistry.ContainsKey(choice))
            {
                var selectedWb = _webhookRegistry[choice];
                targets.Add(new SearchTarget(url, plat, selectedWb.Url, selectedWb.Name));
                Console.WriteLine($"[✔] URL liée au canal : {selectedWb.Name}");
            }
            else
            {
                Console.WriteLine("[!] Choix invalide.");
            }
        }
        return targets;
    }
}