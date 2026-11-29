using Observatory.Framework;

namespace com.github.fredjk_gh.PluginCommon.PluginInterop.Messages
{
    public class ArchivistCoreJournalReplayState : PluginMessageWrapper
    {
        public const string MESSAGE_TYPE = "ArchivistCoreJournalReplayState";

        internal const string FIELD_ACTIVE = "active";

        public static ArchivistCoreJournalReplayState New(bool isActive)
        {
            return new()
            {
                Active = isActive,
            };
        }

        public static bool TryUnmarshal(PluginMessageWrapper msg, out PluginMessageWrapper result)
        {
            result = null;
            try
            {
                result = new ArchivistCoreJournalReplayState(msg.Sender, msg.MessageFromInit);
            }
            catch (Exception) { }
            return result != null;
        }

        protected ArchivistCoreJournalReplayState(Guid? inReplyTo = null) : base(MESSAGE_TYPE, inReplyTo)
        { }

        public ArchivistCoreJournalReplayState(MessageSender sender, PluginMessage msg) : base(sender, msg)
        { }


        protected override Dictionary<string, object> Marshal()
        {
            return new ()
            {
                { FIELD_ACTIVE, Active }
            };
        }

        protected override void Unmarshal()
        {
            if (MessageFromInit.MessageType != MESSAGE_TYPE)
            {
                throw new ArgumentException($"Provided raw message is not unmarshalable by {this.GetType().Name}.");
            }

            Active = Boolean.Parse(MessageFromInit.MessagePayload[FIELD_ACTIVE].ToString());
        }

        public bool Active { get; set; }
    }
}
