using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(IMediator mediator, ILogger<TransactionsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("{transactionId}")]
    public async Task<IActionResult> GetTransactionById(string transactionId)
    {
        try
        {
            var query = new GetTransactionByIdQuery { TransactionId = transactionId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (TransactionNotFoundException ex)
        {
            _logger.LogWarning(ex, "Transaction not found");
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting transaction");
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpGet("client/{clientId}/summary")]
    public async Task<IActionResult> GetTransactionSummary(string clientId)
    {
        try
        {
            var query = new GetTransactionHistoryQuery { ClientId = clientId };
            var transactions = await _mediator.Send(query);
            
            var transactionList = transactions as IEnumerable<TransactionResponse>;
            var summary = new TransactionHistoryResponse
            {
                Transactions = transactionList,
                TotalCount = transactionList?.Count() ?? 0,
                TotalAmount = transactionList?.Sum(t => t.Amount) ?? 0
            };

            return Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting transaction summary");
            return StatusCode(500, new { message = "Internal server error" });
        }
    }
}