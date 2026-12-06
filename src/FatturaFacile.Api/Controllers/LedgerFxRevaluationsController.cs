// <copyright file="LedgerFxRevaluationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.FxRevaluations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The FX revaluation of open items (Laravel "OpenItemFxRevaluationController", module "ledger"): the open receivables and payables in
/// a foreign currency are revalued at the closing rate. Reads need the read level of the module, a run the write level. Send an
/// "Idempotency-Key" header to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/fx-revaluations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerFxRevaluationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 1000;

    /// <summary>
    /// Lists the revaluations ("revaluation_date", grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "general-ledger.fx-revaluations.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FxRevaluationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var date = FxRevaluationPayload.ReadDate(Request.Query);
        var result = await mediator.Send(new ListFxRevaluationsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), date), cancellationToken).ConfigureAwait(false);
        return result.IsValues ? Ok(ApiResponse.Values(result.Values!)) : Ok(ApiResponse.Paged(result.Page!));
    }

    /// <summary>
    /// Revalues the open items at the closing rate and posts the adjustments.
    /// </summary>
    /// <param name="body">The revaluation date and the optional currency.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revaluations that were recorded.</returns>
    [HttpPost(Name = "general-ledger.fx-revaluations.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FxRevaluationDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RunFxRevaluationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxRevaluationPayload.ReadRunAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rows = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.open_items_revalued", "Open items revalued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(rows, message));
    }
}
