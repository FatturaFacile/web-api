// <copyright file="PayrollSwissdecController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PayrollManagement;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The yearly salary declaration in the form Swissdec expects, built from the final payslips. The payroll is not Swissdec certified:
/// the declaration is shown, checked and recorded with a receipt, but it is not sent to the Swissdec channel.
/// Reading needs "payroll.read" and recording a transmission needs "payroll.write".
/// Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll/swissdec")]
[Produces("application/json")]
public sealed class PayrollSwissdecController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Shows the salary declaration of a year (year is required, version is 5.0 or 6.0).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("declaration", Name = "payroll.swissdec.declaration")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SwissdecDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Declaration(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new GetSwissdecDeclarationQuery(reader.ReadInt("year"), reader.ReadText("version"));
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Checks whether the data of a year is complete enough for the salary declaration (year is required, version is 5.0 or 6.0).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("readiness", Name = "payroll.swissdec.readiness")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SwissdecReadinessDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Readiness(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new GetSwissdecReadinessQuery(reader.ReadInt("year"), reader.ReadText("version"));
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows the Swissdec certification status of the payroll.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("status", Name = "payroll.swissdec.status")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SwissdecStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Status(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetSwissdecStatusQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Hands the salary declaration of a year over for the transmission and records the receipt.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("transmissions", Name = "payroll.swissdec.transmissions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissdecReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transmit([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<TransmitSwissdecDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollComplianceDocumentsPayload.TransmitAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }
}
