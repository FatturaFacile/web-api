// <copyright file="BillsPortfolioDossiersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BillsPortfolio;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BillsPortfolio.Protests;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The protest cases of the bills portfolio (Laravel "ProtestController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bills-portfolio/dossiers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BillsPortfolioDossiersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BillsPortfolioController.Module;

    /// <summary>Lists the cases, latest first. Query filters: kind, recovery_status, customer_id and effect_id.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of cases, or the distinct values of a column.</returns>
    [HttpGet(Name = "portfolio.dossiers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DossierDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var filters = new DossierFilters(query["kind"], query["recovery_status"], query["customer_id"], query["effect_id"]);
        var result = await mediator.Send(new ListDossiersQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await TranslateAsync("listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows a case.</summary>
    /// <param name="id">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The case found.</returns>
    [HttpGet("{id:guid}", Name = "portfolio.dossiers.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var dossier = await mediator.Send(new GetDossierQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dossier, await TranslateAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Follows the recovery of a case. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The changes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed case.</returns>
    [HttpPut("{id:guid}", Name = "portfolio.dossiers.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.UpdateDossierAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var dossier = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dossier, await TranslateAsync("dossier_saved", "The case was updated.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Charges the costs back to the customer with a draft debit note. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The charged case.</returns>
    [HttpPost("{id:guid}/recharge", Name = "portfolio.dossiers.recharge")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Recharge(Guid id, CancellationToken cancellationToken)
    {
        var dossier = await mediator.Send(new RechargeDossierCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dossier, await TranslateAsync("dossier_recharged", "The costs were charged back to the customer.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TranslateAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("bills_portfolio.messages." + key, fallback, cancellationToken);
}
