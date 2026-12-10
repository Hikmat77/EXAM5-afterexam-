using System.Net;
using Application.DTOs.auth;
using Application.Interfaces;
using Application.Responces;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V2;

[Authorize]
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/email")]
public class EmailController(
    IEmailSender emailSender,
    ILogger<EmailController> logger) : ControllerBase
{
    private IEmailSender _emailSender = emailSender;
    private ILogger<EmailController> _logger = logger;

    // Send a simple message to any email - only registered (logged in) users
    [HttpPost("send")]
    [Authorize]
    public async Task<ApiResponse<string>> SendEmail(SendEmailRequest request)
    {
        _logger.LogInformation("POST api/Email/send {date}", DateTime.Now);
        try
        {
            await _emailSender.SendEmailAsync(request.To, request.Subject, request.Body);
            return new ApiResponse<string>(HttpStatusCode.OK, "Email sent!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email was not sent to {to}", request.To);
            Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            return new ApiResponse<string>(HttpStatusCode.InternalServerError, "Email was not sent.");
        }
    }
}