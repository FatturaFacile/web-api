// <copyright file="PayrollSettingsController.cs" company="Fattura Facile">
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
/// The Swiss and Italian payroll settings of the company and the set up of the Swiss payroll. Reading needs "payroll.read" and changing
/// needs "payroll.write". A company that has stored no settings reads the defaults. Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll")]
[Produces("application/json")]
public sealed class PayrollSettingsController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Gets the Italian payroll settings.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings/italian", Name = "payroll.settings.italian.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PayrollItalianSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ShowItalian(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetPayrollItalianSettingsQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Changes the Italian payroll settings; the fields that are absent stay as they are.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings/italian", Name = "payroll.settings.italian.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollItalianSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateItalian([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<SavePayrollItalianSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollSetupPayload.ItalianSettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the Swiss payroll settings.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings/swiss", Name = "payroll.settings.swiss.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PayrollSwissSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ShowSwiss(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetPayrollSwissSettingsQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Changes the Swiss payroll settings; the fields that are absent stay as they are.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings/swiss", Name = "payroll.settings.swiss.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollSwissSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSwiss([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<SavePayrollSwissSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollSetupPayload.SwissSettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sets up the Swiss payroll of the company: creates the settings it does not have yet and says whether anything changed.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("setup", Name = "payroll.setup")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollSetupDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Setup(CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new SetupPayrollCommand(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
}
