// <copyright file="BusinessIntelligenceDatasetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BusinessIntelligence;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The datasets of the explorer.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(BusinessIntelligenceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BusinessIntelligenceDatasetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the datasets the caller can read.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("datasets", Name = "business-intelligence.datasets.index")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BiDatasetDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBiDatasetsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("datasetsListed", "Datasets retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Describes one dataset.</summary>
    /// <param name="dataset">The dataset key.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("datasets/{dataset}", Name = "business-intelligence.datasets.show")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<BiDatasetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(string dataset, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBiDatasetQuery(dataset), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("datasetLoaded", "Dataset retrieved", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(BusinessIntelligenceRoutes.Messages + key, fallback, cancellationToken);
}
