🎯 Depop, Mercari & Poshmark Sniper v2.0
Bot de monitoring haute performance pour sniper les pépites sur les marketplaces.

Le bot scanne en boucle les nouvelles annonces sur Depop, Mercari et Poshmark. Dès qu'un article correspond à tes critères, tu reçois une alerte instantanée sur Discord avec prix, photo et lien direct.

🔥 Pourquoi ce bot ?
Multi-plateformes : Gère les 3 sites simultanément.

Multi-threading : Lance autant de recherches que tu veux sur des salons Discord différents.

Furtif : Headers réalistes et délais aléatoires pour esquiver les protections anti-bot (Cloudflare, etc.).

Moderne : Développé sous .NET 10 pour une vitesse d'exécution maximale.

⚙️ Installation
Avoir le SDK .NET 10 installé.

Cloner le projet : git clone [https://github.com/Den1sMd/depop-mercari-poshmark-sniper.git](https://github.com/Den1sMd/depop-mercari-poshmark-sniper.git)

Compiler : dotnet build

Installer les navigateurs Playwright : pwsh bin/Debug/net10.0/playwright.ps1 install

📖 Tutoriel (Setup rapide)
1. Webhook Discord
Crée un webhook sur ton serveur Discord (Paramètres du salon > Intégrations > Webhooks) et garde l'URL.

2. Créer ses filtres
Le bot a besoin d'une URL précise pour ne pas spammer n'importe quoi.

Va sur le site (ex: Depop).

Fais ta recherche avec tes filtres (Prix max, Taille, État).

IMPORTANT : Trie par "Nouveautés" (Newest).

Copie l'URL complète de la barre d'adresse.

3. Lancement
Lance le programme : dotnet run.

Enregistre tes webhooks.

Colle tes URLs de recherche et lie-les à tes webhooks via les IDs.

Tape GO et laisse tourner.

🛡️ Anti-Ban (403 Forbidden)
Les sites n'aiment pas les robots. Pour rester sous les radars :

Délais : Ne descends pas sous les 30-40s de délai par scan sur Depop.

IP : Sur VPS, utilise un proxy résidentiel. Sur une box perso, ça passe large si tu n'abuses pas.

Cookies : Connecte-toi à ton compte dans la fenêtre Chromium qui s'ouvre. Ça "humanise" ton trafic aux yeux du site (pas obligé)

⚠️ Disclaimer
Projet éducatif. Le scraping peut violer les CGU des sites. Je ne suis pas responsable des bans d'IP ou de comptes. Utilise le bot intelligemment.
