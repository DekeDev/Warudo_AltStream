using Warudo.Core.Attributes;
using Warudo.Core.Graphs;

namespace DEKE.AltStream {
    /// <summary>
    /// Node that allows extracting additional information from a <see cref="EventData.Redemption"/>. Requires the original <see cref="EventData"/>
    /// to be an actual redemption, otherwise the necessary data will not be present.
    /// </summary>
    [NodeType(Id = "9d867ef8-aba2-4812-b221-0077bf4c9268", Title = "Get AltStream Reward Redemption Data", Category = "AltStream Integration")]
    public class GetRedemptionDataNode : DataNode {
        private EventData.Redemption m_redemption;
        private string m_from;
        private string m_userInput;
        private int m_cost;
        private string m_pointsName;
        
        [FlowInput]
        public Continuation Enter() {
            m_redemption = EventData.redemption;

            if (m_redemption != null) {
                m_from = m_redemption.from.displayName;
                m_userInput = m_redemption.userInput;
                m_cost = m_redemption.cost;
                m_pointsName = m_redemption.pointsName;
            }
            
            return Exit;
        }
        
        [DataInput] [Description("Redemption Data; must be connected to \"Reward Redeemed\" node.")] [Label("Event Data")]
        public EventData EventData;

        [DataOutput] [Label("From")]
        public string GetFrom() => m_from; 
        
        [DataOutput] [Label("User Input")]
        public string GetUserInput() => m_userInput;
        
        [DataOutput] [Label("Reward Cost")]
        public int GetCost() => m_cost;
        
        [DataOutput] [Label("Channel Points Name")]
        public string GetPointsName() => m_pointsName;
        
        [FlowOutput]
        public Continuation Exit;
    }
}