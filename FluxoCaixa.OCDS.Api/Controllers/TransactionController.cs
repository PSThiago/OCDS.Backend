using FluentValidation;
using FluxoCaixa.OCDS.Application.DTOs;
using FluxoCaixa.OCDS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluxoCaixa.OCDS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransactionsController(
        ITransactionService service,
        ILogger<TransactionsController> logger
    ) : ControllerBase
    {
        [HttpGet("{id:guid}", Name = "GetTransactionById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TransactionResponseDTO))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TransactionResponseDTO>> GetTransactionById(Guid id)
        {
            var transaction = await service.GetByIdAsync(id);
            return transaction is null ? NotFound() : Ok(transaction);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<TransactionResponseDTO>))]
        public async Task<ActionResult<IEnumerable<TransactionResponseDTO>>> GetTransactions(int page = 1, int take = 10)
        {
            var transactions = await service.GetAllAsync(page, take);
            return Ok(transactions ?? []);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(TransactionResponseDTO))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TransactionResponseDTO>> CreateTransaction([FromForm] TransactionCreateDTO dto)
        {
            var user = User.Identity?.Name ?? "System";
            var response = await service.CreateAsync(dto, user);

            logger.LogInformation("Transaction {TransactionId} created by {User}", response.Id, user);

            return CreatedAtRoute("GetTransactionById", new { id = response.Id }, response);
        }

        [HttpPut]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(StatusCodes.Status202Accepted, Type = typeof(TransactionResponseDTO))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TransactionResponseDTO>> UpdateTransaction([FromForm] TransactionUpdateDTO dto)
        {
            var user = User.Identity?.Name ?? "System";
            var response = await service.UpdateAsync(dto, user);

            logger.LogInformation("Transaction {TransactionId} updated by {User}", response.Id, user);

            return AcceptedAtRoute("GetTransactionById", new { id = response.Id }, response);
        }
    }
}
