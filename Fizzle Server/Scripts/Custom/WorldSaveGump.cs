using System;
using System.Collections.Generic;
using Server;
using Server.Gumps;
using Server.Network;
using Server.Mobiles;

namespace Server.Custom
{
    public class WorldSaveGump : Gump
    {
        private static HashSet<Mobile> m_OpenedMobiles = new HashSet<Mobile>();
        private static bool m_IsSaving = false;

        public WorldSaveGump() : base(10, 10)
        {
            Closable = false;
            Disposable = true;
            Dragable = false;
            Resizable = false;
            
            AddPage(0);
            
            // Scroll background (top-left corner)
            AddBackground(0, 0, 200, 120, 300);  // Scroll background
            AddBackground(10, 10, 180, 100, 9350); // Inner paper area
            
            // Title
            AddHtml(15, 15, 170, 20, "<CENTER><BASEFONT COLOR=#000000><B>WORLD SAVE</B></BASEFONT></CENTER>", false, false);
            
            // Separator line
            AddImageTiled(20, 38, 160, 2, 2624);
            
            // Message
            AddHtml(15, 45, 170, 40, "<CENTER><BASEFONT COLOR=#8B4513>Saving world...</BASEFONT></CENTER>", false, false);
            
            // Hourglass icon
            AddItem(80, 70, 6167);
        }

        public static void Initialize()
        {
            EventSink.WorldBeforeSave += EventSink_WorldBeforeSave;
            EventSink.WorldSave += EventSink_WorldSave;
        }

        private static void EventSink_WorldBeforeSave(WorldBeforeSaveEventArgs e)
        {
            if (m_IsSaving)
                return;
                
            m_IsSaving = true;
            
            foreach (NetState state in NetState.Instances)
            {
                if (state.Mobile != null && !m_OpenedMobiles.Contains(state.Mobile))
                {
                    state.Mobile.SendGump(new WorldSaveGump());
                    m_OpenedMobiles.Add(state.Mobile);
                }
            }
        }

        private static void EventSink_WorldSave(WorldSaveEventArgs e)
        {
            if (!m_IsSaving)
                return;
            
            // Show gump for 5 seconds before auto-closing
            Timer.DelayCall(TimeSpan.FromSeconds(5), CloseAllGumps);
        }
        
        private static void CloseAllGumps()
        {
            foreach (Mobile m in m_OpenedMobiles)
            {
                if (m != null && !m.Deleted && m.NetState != null)
                {
                    m.CloseGump(typeof(WorldSaveGump));
                }
            }
            
            m_OpenedMobiles.Clear();
            m_IsSaving = false;
        }
    }
}
