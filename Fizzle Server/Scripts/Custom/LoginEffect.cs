using System;
using System.Collections.Generic;

using Server;
using Server.Mobiles;
using Server.Network;

namespace Server.Custom
{
    public class LoginEffect
    {
        private static Dictionary<Serial, List<KeyValuePair<Serial, int>>> m_OriginalHues = new Dictionary<Serial, List<KeyValuePair<Serial, int>>>();
        private static Dictionary<Serial, LogoutEffectTimer> m_LogoutTimers = new Dictionary<Serial, LogoutEffectTimer>();

        public static void Initialize()
        {
            EventSink.Login += OnLogin;
            EventSink.Disconnected += OnDisconnected;
            EventSink.Logout += OnLogout;
            EventSink.WorldSave += OnWorldSave;
        }

        private static void OnWorldSave(WorldSaveEventArgs e)
        {
            // Restore all original hues before saving to prevent grey hues from being persisted
            foreach (KeyValuePair<Serial, List<KeyValuePair<Serial, int>>> entry in m_OriginalHues)
            {
                PlayerMobile pm = World.FindMobile(entry.Key) as PlayerMobile;
                if (pm == null || pm.Deleted)
                    continue;

                foreach (KeyValuePair<Serial, int> kvp in entry.Value)
                {
                    if (kvp.Key == pm.Serial)
                    {
                        pm.SolidHueOverride = kvp.Value;
                    }
                    else
                    {
                        Item item = World.FindItem(kvp.Key);
                        if (item != null && !item.Deleted)
                            item.Hue = kvp.Value;
                    }
                }
            }

            m_OriginalHues.Clear();
        }

        private static void OnLogin(LoginEventArgs e)
        {
            Mobile m = e.Mobile;
            if (m is PlayerMobile pm)
            {
                // Stop any logout timer
                if (m_LogoutTimers.TryGetValue(pm.Serial, out LogoutEffectTimer timer))
                {
                    timer.Stop();
                    m_LogoutTimers.Remove(pm.Serial);
                }

                // Restore original hues
                if (m_OriginalHues.TryGetValue(pm.Serial, out List<KeyValuePair<Serial, int>> hues))
                {
                    foreach (KeyValuePair<Serial, int> kvp in hues)
                    {
                        if (kvp.Key == pm.Serial)
                        {
                            pm.SolidHueOverride = kvp.Value;
                        }
                        else
                        {
                            Item item = World.FindItem(kvp.Key);
                            if (item != null && !item.Deleted)
                                item.Hue = kvp.Value;
                        }
                    }
                    m_OriginalHues.Remove(pm.Serial);
                }

                Point3D loginLocation = pm.Location;
                Effects.SendLocationEffect(loginLocation, pm.Map, 0x3728, 10, 50); // Duration set to 50 to make it last about 1 second
                pm.PlaySound(0x1FE);
                if (pm.AccessLevel <= AccessLevel.Player)
                    pm.PublicOverheadMessage(MessageType.Label, 0x481, false, "[Logging In]"); // White text, only for non-staff
            }
        }

        private static void OnDisconnected(DisconnectedEventArgs e)
        {
            Mobile m = e.Mobile;
            if (m is PlayerMobile pm && pm.Map != Map.Internal)
            {
                // Start logout timer
                LogoutEffectTimer timer = new LogoutEffectTimer(pm);
                m_LogoutTimers[pm.Serial] = timer;
                timer.Start();

                // Make everything gray
                List<KeyValuePair<Serial, int>> hues = new List<KeyValuePair<Serial, int>>();
                int grayHue = 0x3B2; // Dark gray

                // Store and set mobile solid hue
                if (pm.SolidHueOverride != grayHue)
                {
                    hues.Add(new KeyValuePair<Serial, int>(pm.Serial, pm.SolidHueOverride));
                    pm.SolidHueOverride = grayHue;
                }

                // Store and set equipment hues
                foreach (Item item in pm.Items)
                {
                    if (item != null && !item.Deleted && IsEquipmentLayer(item.Layer) && item.Hue != grayHue)
                    {
                        hues.Add(new KeyValuePair<Serial, int>(item.Serial, item.Hue));
                        item.Hue = grayHue;
                    }
                }

                // Store and set mount hue
                if (pm.Mount != null)
                {
                    Item mountItem = pm.Mount as Item;
                    if (mountItem != null && mountItem.Hue != grayHue)
                    {
                        hues.Add(new KeyValuePair<Serial, int>(mountItem.Serial, mountItem.Hue));
                        mountItem.Hue = grayHue;
                    }
                }

                if (hues.Count > 0)
                    m_OriginalHues[pm.Serial] = hues;
            }
        }

        private static bool IsEquipmentLayer(Layer layer)
        {
            return layer >= Layer.FirstValid && layer <= Layer.LastValid && layer != Layer.Backpack && layer != Layer.Bank;
        }

        private static void OnLogout(LogoutEventArgs e)
        {
            Mobile m = e.Mobile;
            if (m is PlayerMobile)
            {
                Point3D logoutLocation = m.LogoutLocation;
                Effects.SendLocationEffect(logoutLocation, m.LogoutMap, 0x3728, 10, 50); // Same effect as login
                // Note: Sound might not play since mobile is internalizing, but effect should work
            }
        }
    }

    public class LogoutEffectTimer : Timer
    {
        private Mobile m_Mobile;

        public LogoutEffectTimer(Mobile m) : base(TimeSpan.FromSeconds(15.0), TimeSpan.FromSeconds(15.0))
        {
            m_Mobile = m;
        }

        protected override void OnTick()
        {
            if (m_Mobile == null || m_Mobile.Deleted || m_Mobile.Map == Map.Internal)
            {
                Stop();
                return;
            }

            if (m_Mobile.AccessLevel <= AccessLevel.Player)
            {
                m_Mobile.PublicOverheadMessage(MessageType.Label, 0x481, false, "[Logging Out]"); // White text, only for non-staff
                Effects.SendLocationEffect(m_Mobile.Location, m_Mobile.Map, 0x3735, 10, 10); // Fizzle effect at feet
            }
        }
    }
}
