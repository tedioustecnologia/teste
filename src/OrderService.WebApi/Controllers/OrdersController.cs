using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Common.Models;
using OrderService.Application.Orders.Commands.CreateOrder;
using OrderService.Application.Orders.Commands.DeleteOrder;
using OrderService.Application.Orders.Commands.UpdateOrder;
using OrderService.Application.Orders.Queries.GetOrderDetails;
using OrderService.Application.Orders.Queries.ListOrders;

namespace OrderService.WebApi.Controllers;

/// <summary>
/// Gerenciamento de pedidos - Operações de CRUD e consultas
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IMediator mediator, ILogger<OrdersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Cria um novo pedido
    /// </summary>
    /// <param name="command">Dados do pedido a ser criado</param>
    /// <returns>ID do pedido criado</returns>
    /// <response code="201">Pedido criado com sucesso</response>
    /// <response code="400">Dados inválidos</response>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
    {
        _logger.LogInformation("Creating new order with {ItemCount} items", command.Items?.Count ?? 0);
        var result = await _mediator.Send(command);
        
        if (result.IsSuccess)
        {
            _logger.LogInformation("Order created successfully with ID: {OrderId}", result.Value);
        }
        
        return MapResult(result, () => CreatedAtAction(nameof(GetById), new { id = result.Value }, result.Value));
    }

    /// <summary>
    /// Atualiza um pedido existente
    /// </summary>
    /// <param name="id">ID do pedido</param>
    /// <param name="command">Novos dados do pedido</param>
    /// <returns>Resultado da operação</returns>
    /// <response code="200">Pedido atualizado com sucesso</response>
    /// <response code="400">Dados inválidos</response>
    /// <response code="404">Pedido não encontrado</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateOrderCommand command)
    {
        if (id != command.Id)
        {
            _logger.LogWarning("ID mismatch in update request. Route ID: {RouteId}, Command ID: {CommandId}", id, command.Id);
            return BadRequest(new { error = "ID mismatch between route and body" });
        }

        _logger.LogInformation("Updating order {OrderId}", id);
        var result = await _mediator.Send(command);
        return MapResult(result, Ok);
    }

    /// <summary>
    /// Exclui um pedido
    /// </summary>
    /// <param name="id">ID do pedido</param>
    /// <returns>Resultado da operação</returns>
    /// <response code="204">Pedido excluído com sucesso</response>
    /// <response code="404">Pedido não encontrado</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting order {OrderId}", id);
        var result = await _mediator.Send(new DeleteOrderCommand(id));
        return MapResult(result, NoContent);
    }

    /// <summary>
    /// Lista todos os pedidos com paginação
    /// </summary>
    /// <param name="page">Número da página (padrão: 1)</param>
    /// <param name="pageSize">Tamanho da página (padrão: 20, máx: 100)</param>
    /// <param name="status">Filtro por status do pedido (opcional)</param>
    /// <returns>Lista de pedidos</returns>
    /// <response code="200">Lista retornada com sucesso</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<OrderReadModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? status = null)
    {
        if (pageSize > 100) pageSize = 100;
        if (page < 1) page = 1;
        
        _logger.LogDebug("Fetching orders - Page: {Page}, PageSize: {PageSize}, Status: {Status}", page, pageSize, status ?? "all");
        var result = await _mediator.Send(new ListOrdersQuery(page, pageSize, status));
        return MapResult(result, () => Ok(result.Value));
    }

    /// <summary>
    /// Obtém detalhes de um pedido específico
    /// </summary>
    /// <param name="id">ID do pedido</param>
    /// <returns>Detalhes do pedido</returns>
    /// <response code="200">Pedido encontrado</response>
    /// <response code="404">Pedido não encontrado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OrderReadModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        _logger.LogDebug("Fetching order {OrderId}", id);
        var result = await _mediator.Send(new GetOrderDetailsQuery(id));
        return MapResult(result, () => Ok(result.Value));
    }

    private IActionResult MapResult(Result result, Func<IActionResult> successAction)
    {
        if (result.IsSuccess)
        {
            return successAction();
        }

        var firstError = result.Errors.FirstOrDefault();
        if (firstError == null) return BadRequest();

        return firstError.Code switch
        {
            "NotFound" => NotFound(new { errors = result.Errors }),
            "Validation" => BadRequest(new { errors = result.Errors }),
            _ => BadRequest(new { errors = result.Errors })
        };
    }
}
