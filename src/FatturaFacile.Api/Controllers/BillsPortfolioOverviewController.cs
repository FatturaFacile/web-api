// <copyright file="BillsPortfolioOverviewController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BillsPortfolio;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BillsPortfolio.Dashboard;
using FatturaFacile.Application.BillsPortfolio.Lists;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The dashboard and the castelletto of the bills portfolio (Laravel "LookupController" and "SettingsController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bills-portfolio")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BillsPortfolioOverviewController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BillsPortfolioController.Module;

    /// <summary>The KPI cards of the vault, the castelletto and the protest cases.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("dashboard", Name = "portfolio.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PortfolioDashboardDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var dashboard = await mediator.Send(new GetPortfolioDashboardQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dashboard, await TranslateAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The castelletto of every bank account: ceiling, used, available.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The castelletti.</returns>
    [HttpGet("castelletto", Name = "portfolio.castelletto")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CastellettoDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Castelletto(CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new GetCastellettoQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, await TranslateAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Sets the castelletto for discount and SBF of a bank account.</summary>
    /// <param name="bankAccountId">The bank account.</param>
    /// <param name="body">The ceiling ("fido_castelletto_sbf_sconto").</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The castelletto.</returns>
    [HttpPut("castelletto/{bankAccountId:guid}", Name = "portfolio.castelletto.ceiling")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CastellettoDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ceiling(Guid bankAccountId, [FromBody] JsonElement body, [FromServices] IValidator<SetCastellettoCeilingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioListPayload.CeilingAsync(bankAccountId, body, validator, cancellationToken).ConfigureAwait(false);
        var castelletto = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(castelletto, await TranslateAsync("ceiling_saved", "The castelletto was saved.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TranslateAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("bills_portfolio.messages." + key, fallback, cancellationToken);
}
