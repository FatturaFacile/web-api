// <copyright file="FxHedgingComplianceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.FxHedging;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FxHedging.Compliance;
using FatturaFacile.Application.FxHedging.SafeHarbour;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The ESTV safe harbour rates, the compliance audit trail and the OIC 32 / FER 27 disclosure report, module "treasury".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fx-hedging")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FxHedgingComplianceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = FxHedgingController.Module;

    /// <summary>Lists the ESTV / AFC annual safe harbour interest rates, the latest year first. Query filters: fiscal_year and currency.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of rates, or the distinct values of a column.</returns>
    [HttpGet("safe-harbour-rates", Name = "fx-hedging.safe-harbour-rates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SafeHarbourRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Rates(CancellationToken cancellationToken)
    {
        var query = new ListSafeHarbourRatesQuery(GridRequestReader.Read(Request.Query), FxHedgingPayload.SafeHarbourFilter(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fx_hedging.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Stores the safe harbour rate of the company for a year, currency, direction and category; a rate of the same key is replaced. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    [HttpPost("safe-harbour-rates", Name = "fx-hedging.safe-harbour-rates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SafeHarbourRateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRate([FromBody] JsonElement body, [FromServices] IValidator<StoreSafeHarbourRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FxHedgingPayload.SafeHarbourAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.rate_saved", "The rate was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>
    /// Lists the audit trail of the safe harbour checks (breaches, blocked operations, withholding tax at risk), the latest first. Query filters:
    /// subject_type, subject_id and status.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of findings, or the distinct values of a column.</returns>
    [HttpGet("compliance/findings", Name = "fx-hedging.compliance.findings")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FindingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Findings(CancellationToken cancellationToken)
    {
        var query = new ListFindingsQuery(GridRequestReader.Read(Request.Query), FxHedgingPayload.FindingFilter(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fx_hedging.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Builds the OIC 32 Nota Integrativa or Swiss GAAP FER 27 disclosure of the derivatives of a year. Query: year and jurisdiction.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("compliance/report", Name = "fx-hedging.compliance.report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ComplianceReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Report(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(FxHedgingPayload.ReportQuery(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.report_ready", "The report is ready.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
