using Warudo.Core.Attributes;
using Warudo.Core.Graphs;

namespace DEKE.AltStream {
    /// <summary>
    /// Base node used for SSE events from the AltStream API. Sets up access to the parent plugin and some base events.
    /// An <see cref="EventType"/> has to be set in every class that inherits from this one. Cannot be used by itself.
    /// </summary>
    public abstract class EventNode : Node {
        protected abstract EventType EventType { get; set; }
        protected EventData CurrentData { get; set; }
        protected AltStream MyPlugin;
        
        [FlowOutput] 
        public Continuation OnTrigger;
        
        [DataOutput] [Label("Event Data")]
        public EventData GetEventData() => CurrentData;
        
        protected override void OnCreate() {
            base.OnCreate();
            MyPlugin = (AltStream)Plugin;
            MyPlugin.EventReceived += Plugin_OnEventReceived;
        }

        protected override void OnDestroy() {
            base.OnDestroy();
            MyPlugin.EventReceived -= Plugin_OnEventReceived;
        }

        protected virtual void Plugin_OnEventReceived(EventType eventType, EventData eventData) {
            CurrentData = eventData;
        }
    }
}