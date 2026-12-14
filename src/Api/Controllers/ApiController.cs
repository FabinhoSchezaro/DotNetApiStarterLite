using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Results;

namespace Api.Controllers;

[ApiController]
[Authorize]
public abstract class ApiController : ControllerBase
{
    protected IActionResult FromResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error.Code switch
        {
            "Products.NotFound" => NotFound(result.Error),
            _ => BadRequest(result.Error)
        };
    }

    protected IActionResult FromResult(Result result)
    {
        return result.IsSuccess
            ? NoContent()
            : BadRequest(result.Error);
    }
}
