// <copyright file="RmaEngineWorkbenchController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.RmaEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Application.RmaEngine.Eligibility;
using FatturaFacile.Application.RmaEngine.Labels;
using FatturaFacile.Application.RmaEngine.Queue;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The workbench of the RMA engine, module "rma_engine" (Laravel "RmaController"): the KPI strip, the original sales a return can
/// refer to, the carriers and the lookup of a scanned barcode.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(RmaEngineModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RmaEngineWorkbenchController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the KPI strip: pending approvals, returns in transit, awaiting inspection and ready for settlement.</summary>
    /// <param name="filters">The optional filters; the status and the stage are ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The KPIs.</returns>
    [HttpGet("summary", Name = "rma_engine.summary")]
    [ModuleAccess(RmaEngineModule.Code)]
    [ProducesResponseType<ApiResponse<RmaSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Summary([FromQuery] RmaQueueFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return SummaryAsync(filters, cancellationToken);
    }

    /// <summary>Lists the original invoices and sales orders a return can refer to, with the returnable quantity of every line.</summary>
    /// <param name="filters">The optional filters: customer, type, search and legal entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sources.</returns>
    [HttpGet("sources", Name = "rma_engine.sources")]
    [ModuleAccess(RmaEngineModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RmaSourceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Sources([FromQuery] RmaEngineSourceFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return SourcesAsync(filters, cancellationToken);
    }

    /// <summary>Lists the carriers that can book a prepaid return label.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The carriers.</returns>
    [HttpGet("carriers", Name = "rma_engine.carriers")]
    [ModuleAccess(RmaEngineModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RmaCarrierDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Carriers(CancellationToken cancellationToken)
    {
        var carriers = await mediator.Send(new ListRmaCarriersQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(carriers, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Resolves a scanned RMA barcode or tracking number to its return (mobile scanner).</summary>
    /// <param name="barcode">The scanned RMA number or tracking number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return with its lines, history and documents.</returns>
    [HttpGet("scan/{barcode}", Name = "rma_engine.scan")]
    [ModuleAccess(RmaEngineModule.Code)]
    [ProducesResponseType<ApiResponse<RmaAuthorizationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Scan(string barcode, CancellationToken cancellationToken)
    {
        var rma = await mediator.Send(new ScanRmaAuthorizationQuery(barcode), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rma, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> SummaryAsync(RmaQueueFilterQuery filters, CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(new GetRmaSummaryQuery(filters.ToFilter()), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> SourcesAsync(RmaEngineSourceFilterQuery filters, CancellationToken cancellationToken)
    {
        var sources = await mediator.Send(filters.ToQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sources, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> LoadedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("rma_engine.messages.loaded", "Data retrieved successfully.", cancellationToken);
}
