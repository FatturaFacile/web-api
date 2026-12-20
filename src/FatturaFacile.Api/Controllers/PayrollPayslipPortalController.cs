// <copyright file="PayrollPayslipPortalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PayrollManagement;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The anonymous route an employee opens a delivered payslip with: the token of the link in the path and the birth date in the body.
/// A wrong, expired or locked link answers 404 whatever the reason. The route is rate limited per client address.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/portal/payslips")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.PayslipPortalPolicy)]
public sealed class PayrollPayslipPortalController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Opens a delivered payslip.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{token}", Name = "portal.payslips.open")]
    [ProducesResponseType<ApiResponse<PayrollPayslipDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Open(string token, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<OpenPayslipLinkQuery> validator, CancellationToken cancellationToken)
    {
        var query = await PayrollComplianceDocumentsPayload.OpenPayslipAsync(token, body, validator, cancellationToken).ConfigureAwait(false);
        var payslip = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payroll.message.payslip_opened", "Payslip", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(payslip, message));
    }
}
