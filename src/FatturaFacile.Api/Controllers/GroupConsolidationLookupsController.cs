// <copyright file="GroupConsolidationLookupsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.GroupConsolidation;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Lookups of the group consolidation screens (module "group_consolidation").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GroupConsolidationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GroupConsolidationLookupsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The codes and companies of the screens.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dictionary", Name = "group-consolidation.dictionary")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<GroupDictionaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dictionary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGroupDictionaryQuery(), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The group chart of accounts; "standard" filters it.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("coa-presets", Name = "group-consolidation.coa-presets")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GroupChartPresetDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ChartPresets(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGroupChartPresetsQuery(new QueryReader(Request.Query).ReadText("standard")), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("CONS.MSG." + key, fallback, cancellationToken);
}
