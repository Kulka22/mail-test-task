using Microsoft.AspNetCore.Mvc;

namespace Anserem.Mail.Web.Controllers;

[ApiController]
[Route("emails")]
public class EmailsController(CopyRuleProcessor processor) : ControllerBase
{
    [HttpPost("apply-copy-rules")]
    public ActionResult<EmailMessage> ApplyCopyRules([FromBody] EmailMessage email)
    {
        try
        {
            return Ok(processor.Process(email));
        }
        catch (FormatException exception)
        {
            return Problem(
                title: "Некорректный список получателей",
                detail: exception.Message,
                statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
