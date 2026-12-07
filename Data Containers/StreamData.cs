using System;

namespace DEKE.AltStream {
    /// <summary>
    /// Container class to allow for clean deserialization of data from AltStream SSE events.
    /// Handles the endpoint: /api/v2/chat/stream
    ///
    /// Data structure and docs based on API code provided by fletch (codeberg.org/fletchmakes)
    /// </summary>
    [Serializable]
    public class StreamData : IDataContainer {
        /// <summary>Message ID</summary>
        public string id;
        /// <summary>Message type</summary>
        public string type;
        /// <summary>How the chat message was created - "local" is a user typing into the chatbox</summary>
        public string source;
        /// <summary>Epoch time when the message was sent</summary>
        public ulong sentAt;
        /// <summary>Details about the event's author</summary>
        public User author;
        /// <summary>Details about the event's message</summary>
        public Message message;
        /// <summary>Details about the event's message reply</summary>
        public Reply reply;
        /// <summary>Details about the incoming raid</summary>
        public Raid raid;
        /// <summary>Details about the tip / subscription / shop</summary>
        public KofiEvent kofi;
        /// <summary>Details about the shoutout</summary>
        public Shoutout shoutout;
        /// <summary>Details about the channel point redemption</summary>
        public Redemption redemption;

        /// <summary>
        /// Class holding AltStream user information
        /// </summary>
        [Serializable]
        public class User {
            /// <summary>User ID</summary>
            public string id;
            /// <summary>User's display name</summary>
            public string displayName;
            /// <summary>User's channel name</summary>
            public string channelName;
            /// <summary>User's pronouns</summary>
            public string pronouns;
            /// <summary>User's color (of form "#123abc")</summary>
            public string color;
            /// <summary>User's channel roles</summary>
            public Roles roles;
            /// <summary>Array of badges the user has available</summary>
            public string[] badges;
            /// <summary>Indicates if this message was sent by a bot</summary>
            public bool? isBot;
            
            /// <summary>
            /// Class holding all of a user's channel roles
            /// </summary>
            [Serializable]
            public class Roles {
                /// <summary>Is the user the broadcaster?</summary>
                public bool broadcaster;
                /// <summary>Is the user a moderator?</summary>
                public bool moderator;
                /// <summary>Is the user a subscriber?</summary>
                public bool channelSubscriber;
                /// <summary>Is the user an AltStream subscriber?</summary>
                public bool altstreamSubscriber;
                /// <summary>Is the user a follower?</summary>
                public bool follower;
            }
        }

        /// <summary>
        /// Class holding data for a sent chat message
        /// </summary>
        [Serializable]
        public class Message {
            /// <summary>Message ID</summary>
            public string id;
            /// <summary>Text content of the message</summary>
            public string text;
            /// <summary>If the message is a sticker, extra details about the sticker used</summary>
            public Sticker sticker;
            
            /// <summary>
            /// Class holding info about a used sticker in chat
            /// </summary>
            [Serializable]
            public class Sticker {
                public string url;
                public string name;
            }
        }

        /// <summary>
        /// Class holding context info if the message is a reply to another message
        /// </summary>
        [Serializable]
        public class Reply {
            /// <summary>Message ID that was replied to</summary>
            public string messageId;
            /// <summary>Author of the replied-to message (display name)</summary>
            public string messageAuthorDisplayName;
            /// <summary>Author of the replied-to message (channel name)</summary>
            public string messageAuthorChannelName;
        }

        /// <summary>
        /// Class holding data about incoming raids
        /// </summary>
        [Serializable]
        public class Raid {
            /// <summary>How many viewers came along with the raid</summary>
            public int viewers;
            /// <summary>Details about the channel that raided in</summary>
            public User from;
        }

        /// <summary>
        /// Class holding data about Kofi events
        /// </summary>
        [Serializable]
        public class KofiEvent {
            /// <summary>Text username that matches the "from" field on Ko-Fi donations</summary>
            public string from;
            /// <summary>Actual username on Ko-Fi</summary>
            public string username;
            /// <summary>Decimal amount (String) of the donation (i.e. "5.00")</summary>
            public string amount;
            /// <summary>Currency code of the donation (i.e. "USD")</summary>
            public string currency;
            /// <summary>Optional message that was sent along with the donation</summary>
            public string message;
            /// <summary>If type is "subscription", the name of the tier subscribed at</summary>
            public string tierName;
            /// <summary>Whether or not this is the first subscription payment</summary>
            public bool? isFirstSubscriptionPayment;
            /// <summary>If type is "shop", which items were purchased</summary>
            public string items;
        }

        /// <summary>
        /// Class holding user data for shoutout targets
        /// </summary>
        [Serializable]
        public class Shoutout {
            /// <summary>Details about the user who was targeted by the shoutout</summary>
            public User target;
        }
        
        /// <summary>
        /// Class holding data for the current channel point redemption
        /// </summary>
        [Serializable]
        public class Redemption {
            /// <summary>Details about the user that redeemed the reward</summary>
            public User from;
            /// <summary>Name of the reward</summary>
            public string rewardName;
            /// <summary>How much the reward cost</summary>
            public int cost;
            /// <summary>Name of this channel's channel points</summary>
            public string pointsName;
            /// <summary>Text the user added to the redemption</summary>
            public string userInput;
        }
    }
}