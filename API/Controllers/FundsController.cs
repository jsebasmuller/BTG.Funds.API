using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FundsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<FundsController> _logger;

    public FundsController(IMediator mediator, ILogger<FundsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] SubscribeToFundCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InsufficientBalanceException ex)
        {
            _logger.LogWarning(ex, "Insufficient balance");
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error subscribing to fund");
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpPost("cancel")]
    public async Task<IActionResult> Cancel([FromBody] CancelSubscriptionCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (SubscriptionNotFoundException ex)
        {
            _logger.LogWarning(ex, "Subscription not found");
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error canceling subscription");
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpGet("history/{clientId}")]
    public async Task<IActionResult> GetHistory(string clientId)
    {
        try
        {
            var query = new GetTransactionHistoryQuery { ClientId = clientId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting transaction history");
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpGet("available")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAvailableFunds()
    {
        try
        {
            var query = new GetAvailableFundsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available funds");
            return StatusCode(500, new { message = "Internal server error" });
        }
    }
}