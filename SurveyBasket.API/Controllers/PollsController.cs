using Asp.Versioning;
using Microsoft.AspNetCore.RateLimiting;
using SurveyBasket.API.Abstractions.Consts;

namespace SurveyBasket.API.Controllers;

[ApiVersion(1,Deprecated = true)]
[ApiVersion(2)]
[Route("api/v{v:apiVersion}/[controller]")]
[ApiController]

public class PollsController(IPollService pollService):ControllerBase
    {
    private readonly IPollService _pollService = pollService;

    [HttpGet("")]
    //[HasPermission(Permissions.GetPolls)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
        return Ok(await _pollService.GetAllAsync(cancellationToken));
        }

    [MapToApiVersion(1)]
    [HttpGet("current")]
    [Authorize(Roles = DefaultRoles.Member.Name)]
    [EnableRateLimiting("userLimit")]
    public async Task<IActionResult> GetCurrentV1(CancellationToken cancellationToken)
        {
        return Ok(await _pollService.GetCurrentAsyncV1(cancellationToken));
        }

    [MapToApiVersion(2)]
    [HttpGet("current")]
    [Authorize(Roles = DefaultRoles.Member.Name)]
    [EnableRateLimiting("userLimit")]
    public async Task<IActionResult> GetCurrentV2(CancellationToken cancellationToken)
        {
        return Ok(await _pollService.GetCurrentAsyncV2(cancellationToken));
        }

    [HttpGet("{id}")]
    [HasPermission(Permissions.GetPolls)]
    public async Task<IActionResult> Get([FromRoute] int id)
        {
        var result = await _pollService.GetAsync(id);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

    [HttpPost("")]
    [HasPermission(Permissions.AddPolls)]
    public async Task<IActionResult> Add(PollRequest request,
        [FromServices] IValidator<PollRequest> validator,
        CancellationToken cancellation)
        {
        var result = await _pollService.AddAsync(request,cancellation);

        return result.IsSuccess
            ? CreatedAtAction(nameof(Get),new { id = result.Value.Id },result.Value) : result.ToProblem();
        }

    [HttpPut("{id}")]
    [HasPermission(Permissions.UpdatePolls)]
    public async Task<IActionResult> Update(int id,PollRequest request,CancellationToken cancellationToken)
        {
        var result = await _pollService.UpdateAsync(id,request,cancellationToken);

        return result.IsSuccess ? NoContent()
           : result.ToProblem();
        }

    [HttpDelete("{id}")]
    [HasPermission(Permissions.DeletePolls)]
    public async Task<IActionResult> Delete(int id,CancellationToken cancellationToken)
        {
        var result = await _pollService.DeleteAsync(id,cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblem();
        }

    [HttpPut("{id}/toggle-publish")]
    [HasPermission(Permissions.UpdatePolls)]
    public async Task<IActionResult> TogglePublish(int id,CancellationToken cancellationToken)
        {
        var result = await _pollService.TogglePublishStatusAsync(id,cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
