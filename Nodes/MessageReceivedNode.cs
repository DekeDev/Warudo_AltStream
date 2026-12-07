using UnityEngine;
using Warudo.Core.Attributes;

namespace DEKE.AltStream {
    /// <summary>
    /// Event Node that gets triggered when a normal chat message has been received
    /// </summary>
    [NodeType(Id = "06653c99-8127-4f51-8322-b40eb5975003", Title = "On AltStream Message Received", Category = "AltStream Integration")]
    public class MessageReceivedNode : EventNode {
        protected override EventType EventType { get; set; } = EventType.MessageReceived;

        [DataOutput] [Label("Message")]
        public string Message() => CurrentData.message.text;

        [DataOutput] [Label("Author")]
        public string Author() => CurrentData.author.displayName;
        
        protected override void Plugin_OnEventReceived(EventType eventType, EventData eventData) {
            base.Plugin_OnEventReceived(eventType, eventData);
            if (EventType != eventType) {
                Debug.Log($"[DEKE.AltStream.RewardRedeemedNode] EventType ({eventType}) doesn't match!");
                return;
            }
            
            Debug.Log($"[DEKE.AltStream.RewardRedeemedNode] Invoking flow...");
            InvokeFlow(nameof(OnTrigger));
        }
    }
}