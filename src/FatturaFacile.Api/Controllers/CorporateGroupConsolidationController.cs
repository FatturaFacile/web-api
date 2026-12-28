// <copyright file="CorporateGroupConsolidationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CorporateGroup;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Consolidation runs over the companies of a corporate group.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CorporateGroupRoutes.Root + "/consolidation/runs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CorporateGroupConsolidationController(ISender mediator) : ControllerBase
{
    /// <summary>Lists the runs whose companies the user reaches.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "corporate-group.consolidation.index")]
    [ModuleAccess(CorporateGroupRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsolidationRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListConsolidationRunsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>Consolidates the books of a period. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report of the new run.</returns>
    [HttpPost(Name = "corporate-group.consolidation.store")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsolidationReportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RunConsolidationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CorporateGroupOperationsPayload.ConsolidationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var report = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(report));
    }

    /// <summary>The trial balance, eliminations and statements of a run.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("{id:guid}", Name = "corporate-group.consolidation.show")]
    [ModuleAccess(CorporateGroupRoutes.Module)]
    [ProducesResponseType<ApiResponse<ConsolidationReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new GetConsolidationRunQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }
}
