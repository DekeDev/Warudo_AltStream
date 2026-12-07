using System;
using Warudo.Core.Attributes;
using Warudo.Core.Graphs;

namespace DEKE.AltStream {
    /// <summary>
    /// Gets the author data for any AltStream event. This can be connected to any node that returns a <see cref="EventData"/>,
    /// since the API (should) always send an author package with it.
    /// </summary>
    [NodeType(Id = "4201f526-5f3c-4460-8a7a-8e1abddcbefa", Title = "Get AltStream Event Author Data", Category = "AltStream Integration")]
    public class GetEventAuthorDataNode : DataNode {
        private string m_id;
        private string m_displayName;
        private string m_channelName;
        private string m_pronouns;
        private string m_color;
        private string[] m_badges;
        
        [FlowInput]
        public Continuation Enter() {
            if (EventData == null) {
                m_badges = Array.Empty<string>();
                return Exit;
            }
            
            m_id = EventData.author.id;
            m_displayName = EventData.author.displayName;
            m_channelName = EventData.author.channelName;
            m_pronouns = EventData.author.pronouns;
            m_color = EventData.author.color;
            m_badges = EventData.author.badges;
            
            return Exit;
        }
        
        [DataInput] [Description("Event Data; must be connected to any Event Data node")]
        public EventData EventData;

        [DataOutput] [Label("ID")] public string GetId() => m_id;
        [DataOutput] [Label("Display name")] public string GetDisplayName() => m_displayName;
        [DataOutput] [Label("Channel name")] public string GetChannelName() => m_channelName;
        [DataOutput] [Label("Pronouns")] public string GetPronouns() => m_pronouns;
        [DataOutput] [Label("Color")] public string GetColor() => m_color;
        [DataOutput] [Label("Badges array")] public string[] GetBadges() => m_badges;
        
        [FlowOutput]
        public Continuation Exit;
    }
}