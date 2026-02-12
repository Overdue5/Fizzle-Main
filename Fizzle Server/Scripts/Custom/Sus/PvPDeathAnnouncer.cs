// PvPDeathAnnouncer.cs - Announces PvP deaths with randomized messages and Discord webhook integration
using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Server;
using Server.Mobiles;
using Server.Network;

namespace Server.Misc
{
    public class PvPDeathAnnouncer
    {
        // Discord webhook URL - configure this in your server config
        private static readonly string WebhookUrl = Config.Get("Discord.WebhookUrl",
            "https://discord.com/api/webhooks/1457112548036972728/ncWoD0yXscmq8YJ5RgMaQ0ygLMQreraAYx-Z8XoBmNGKBe0S57LUe5Vm7oqxR7MevPAb");

        // Array of PvP death messages
        private static readonly string[] PvPDeathMessages = new string[]
        {
            "{0} delivers the killing strike against {1}!",
            "{0} strikes {1} down with lethal precision!",
            "{0} claims victory over {1} in a brutal clash!",
            "{0} ends {1}'s life with a decisive blow!",
            "{0} vanquishes {1} in a duel of honor!",
            "{0} slays {1} in a moment of glory!",
            "{0} defeats {1} in a fierce battle!",
            "{0} brings {1}'s reign to an end!",
            "{0} overcomes {1} in a test of strength!",
            "{0} proves superior to {1} in combat!",
            "{0} emerges victorious after battling {1}!",
            "{0} sends {1} to their final resting place!",
            "{0} triumphs over {1} in a deadly encounter!",
            "{0} conquers {1} in a battle for supremacy!",
            "{0} outmatches {1} in a lethal confrontation!",
            "{0} bests {1} in a contest of wills!",
            "{0} dominates {1} in a fight to the death!",
            "{0} subdues {1} in a brutal skirmish!",
            "{0} overwhelms {1} in a savage duel!",
            "{0} annihilates {1} in a merciless assault!"
        };

        // Prevent duplicate messages
        private static DateTime m_LastMessageTime = DateTime.MinValue;

        public static void Initialize()
        {
            EventSink.PlayerDeath += OnPlayerDeath;
        }

        private static void OnPlayerDeath(PlayerDeathEventArgs e)
        {
            Mobile victim = e.Mobile;
            if (victim == null || !victim.Player) return;

            // Prevent duplicate messages within 1 second
            if (DateTime.UtcNow - m_LastMessageTime < TimeSpan.FromSeconds(1))
                return;

            // Check if either player is in a duel - if so, skip PvP death announcement
            // The duel system handles its own death announcements
            // Duel system removed - removed duel checks

            // Find the killer (last damager who is a player)
            Mobile killer = FindPvPKiller(victim);
            if (killer == null || killer == victim || !killer.Player) return;

            // Double-check that killer is also not in a duel
            // Duel system removed - removed duel checks

            // Check if players are in CaveWars - if so, skip PvP death announcement
            try
            {
                if (global::Scripts.Custom.Sus.Events.CaveWars.CaveWars.IsActive &&
                    (global::Scripts.Custom.Sus.Events.CaveWars.CaveWars.Participants.Any(p => p.Player == victim) ||
                     global::Scripts.Custom.Sus.Events.CaveWars.CaveWars.Participants.Any(p => p.Player == killer)))
                    return;
            }
            catch
            {
                // If CaveWars system is not loaded, continue with normal processing
            }

            // Removed PvX system check - now announce all PvP deaths

            // Get player names
            string killerName = killer.Name ?? "Unknown";
            string victimName = victim.Name ?? "Unknown";

            // Select a random message from the array
            string selectedMessage = PvPDeathMessages[Utility.Random(PvPDeathMessages.Length)];
            string formattedMessage = String.Format(selectedMessage, killerName, victimName);

            // Broadcast in-game
            World.Broadcast(0x35, true, formattedMessage);

            // Send to Discord webhook
            SendToDiscordWebhook(formattedMessage);

            // Update last message time
            m_LastMessageTime = DateTime.UtcNow;
        }

        private static Mobile FindPvPKiller(Mobile victim)
        {
            // Check damage entries for the last player who damaged this victim
            foreach (var entry in victim.DamageEntries)
            {
                if (entry.Damager != null && entry.Damager.Player && entry.Damager != victim)
                {
                    return entry.Damager;
                }
            }

            // Fallback: check aggressors
            foreach (var info in victim.Aggressed)
            {
                if (info.Defender == victim && info.Attacker.Player && info.Attacker != victim)
                {
                    return info.Attacker;
                }
            }

            return null;
        }

        private static async void SendToDiscordWebhook(string message)
        {
            if (string.IsNullOrEmpty(WebhookUrl)) return;

            try
            {
                using (WebClient client = new WebClient())
                {
                    client.Headers[HttpRequestHeader.ContentType] = "application/json";

                    // Create Discord webhook payload
                    string payload = $"{{\"content\":\"{message.Replace("\"", "\\\"").Replace("\n", "\\n")}\"}}";

                    // Send asynchronously
                    await Task.Run(() => client.UploadString(WebhookUrl, "POST", payload));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Discord webhook error: {ex.Message}");
            }
        }
    }
}
