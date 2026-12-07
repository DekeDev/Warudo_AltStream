using Warudo.Core.Graphs;

namespace DEKE.AltStream {
    /// <summary>
    /// Base node for any nodes that extract additional data from AltStreams SSE live-events.
    /// Will set up a reference to the parent plugin.
    /// </summary>
    public abstract class DataNode : Node {
        protected AltStream MyPlugin;
        
        protected override void OnCreate() {
            base.OnCreate();
            MyPlugin = (AltStream)Plugin;
        }

        protected override void OnDestroy() {
            base.OnDestroy();
        }
    }
}