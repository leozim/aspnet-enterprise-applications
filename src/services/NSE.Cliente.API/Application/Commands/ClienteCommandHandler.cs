using System.Threading;
using System.Threading.Tasks;
using FluentValidation.Results;
using MediatR;
using NSE.Cliente.API.Application.Events;
using NSE.Cliente.API.Data.Repository;
using NSE.Core.Mediator;
using NSE.Cliente.API.Models;

namespace NSE.Cliente.API.Application.Commands
{
    public class ClienteCommandHandler : CommandHandler, 
        IRequestHandler<RegistrarClienteCommand, ValidationResult>
    {
        private readonly IClienteRepository _clienteRepository;
        public ClienteCommandHandler(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }
        public async Task<ValidationResult> Handle(RegistrarClienteCommand message, CancellationToken cancellationToken)
        {
            if (!message.EhValido()) return message.ValidationResult;
            
            var cliente = new Models.Cliente(message.Id, message.Nome, message.Email, message.Cpf);
            
            var clienteExistente = await _clienteRepository.ObterPorCpf(cliente.Cpf.Numero);
            
            // Validações de negocio!
            if (clienteExistente != null) // Ja existe cliente com o CPF informado
            {
                AdicionarErro("Este CPF já está em uso.");
                return ValidationResult;
            }
            
            // Persistir no banco!
            _clienteRepository.Adicionar(cliente);
            
            cliente.AdicionarEvento(new ClienteRegistradoEvent(message.Id, message.Nome, message.Email, message.Cpf));
            
            return await PersistirDados(_clienteRepository.UnitOfWOrk);
        }
    }
}