using EasyNetQ;

namespace NSE.MessageBus
{
    public class MessageBus : IMessageBus
    {
        private IBus _bus;
    }

    public class IMessageBus
    {
    }
}