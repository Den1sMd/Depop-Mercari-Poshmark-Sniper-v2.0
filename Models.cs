using System;

namespace DepopBot
{
    
    public enum Platform
    {
        Depop,
        Poshmark,
        Mercari
    }

    
    public record SearchTarget(
        string Url,
        Platform Type,
        string WebhookUrl,
        string TargetName
    );
}