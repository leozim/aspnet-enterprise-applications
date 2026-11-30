using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using NSE.Cliente.API.Application.Commands;
using NSE.Core.Controller;
using NSE.Core.Mediator;

namespace NSE.Cliente.API.Controllers
{
    public class ClientesController : MainController
    {
        private readonly IMediatorHandler _mediatorHandler;

        public ClientesController(IMediatorHandler mediatorHandler)
        {
            _mediatorHandler = mediatorHandler;
        }

        // GET
        [HttpGet("clientes")]
        public async Task<IActionResult> Index()
        {
            var resultado = await _mediatorHandler.EnviarComand(new RegistrarClienteCommand(Guid.NewGuid(),"Leonardo", "leo@leo.com", "60760977364", DateTime.Now));
            
            return CustomResponse(resultado);
        }
    }
}