// <copyright file="ItalianPayrollSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianPayroll;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianPayroll;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The settings of the Italian payroll: the codes a payroll consultant uses for the attendance causals, and the ledger accounts of the monthly entry.
/// Reading needs the "italian_payroll" module and changing needs write access to it.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/italian-payroll")]
[Produces("application/json")]
public sealed class ItalianPayrollSettingsController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "italian_payroll";

    /// <summary>Saves the codes a consultant format uses for the causal codes (a causal that is saved again changes its code); answers every code of the format by causal code.</summary>
    /// <param name="body">The request body: consultant_format and the mappings (causal_code, external_code).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("causal-mappings", Name = "italian-payroll.causal-mappings")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, string>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveCausalMappings([FromBody] JsonElement body, [FromServices] IValidator<SaveCausalMappingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianPayrollPayload.CausalMappingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Saves the ledger accounts of the roles of the monthly payroll entry; answers every account by role.</summary>
    /// <param name="body">The request body: the accounts (role, account_id).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("gl-accounts", Name = "italian-payroll.gl-accounts")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, Guid>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveGlAccounts([FromBody] JsonElement body, [FromServices] IValidator<SaveGlAccountsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianPayrollPayload.GlAccountsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }
}
