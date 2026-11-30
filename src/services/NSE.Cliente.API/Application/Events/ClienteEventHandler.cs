using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NSE.Cliente.API.Application.Commands;

namespace NSE.Cliente.API.Application.Events
{
    public class ClienteEventHandler : INotificationHandler<ClienteRegistradoEvent>
    {
        public async Task Handle(ClienteRegistradoEvent notification, CancellationToken cancellationToken)
        {
            throw new System.NotImplementedException();
        }
    }
}