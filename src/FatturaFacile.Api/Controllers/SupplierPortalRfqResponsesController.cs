// <copyright file="SupplierPortalRfqResponsesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>What the invited suppliers answered to the requests for quotation, module "supplier_portal".</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal/rfq-responses")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalRfqResponsesController(ISender mediator) : ControllerBase
{
    /// <summary>The requests with the number of answers.</summary>
    /// <param name="status">issued, awarded or cancelled.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("", Name = "supplier-portal.rfq-responses.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? status, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListSupplierRfqResponsesQuery(status), cancellationToken).ConfigureAwait(false)));

    /// <summary>The bids of a request side by side with the risk flags.</summary>
    /// <param name="rfqId">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("{rfqId:guid}/comparison", Name = "supplier-portal.rfq-responses.comparison")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Comparison(Guid rfqId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSupplierRfqComparisonQuery(rfqId), cancellationToken).ConfigureAwait(false)));
}
