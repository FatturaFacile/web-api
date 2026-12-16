// <copyright file="TreasurySddReturnsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.SddReturns;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The returned, rejected and refunded direct debits, module "treasury" (Laravel "SddCollectionController" returns).</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/sdd/returns")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasurySddReturnsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the direct debits that came back, the latest 500.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The returns.</returns>
    [HttpGet(Name = "treasury.sdd.returns.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SddReturnEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSddReturnsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_returns_retrieved", "SDD returns", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Reads a pain.002 report and records every rejected direct debit: the receivable is reopened, the ledger reversed and the mandate
    /// updated. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The returns that were processed.</returns>
    [HttpPost("import", Name = "treasury.sdd.returns.import")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [ProducesResponseType<ApiResponse<SddReturnImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Import([FromServices] IValidator<ImportSddReturnsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCurrencyPayload.ImportReturnsAsync(HttpContext.Request, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_returns_imported", "Returns processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records one returned direct debit from an unpaid notice of the bank. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The return.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the return.</returns>
    [HttpPost(Name = "treasury.sdd.returns.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SddReturnEventDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RecordSddReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCurrencyPayload.ReturnAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.sdd_return_recorded", "Return recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
