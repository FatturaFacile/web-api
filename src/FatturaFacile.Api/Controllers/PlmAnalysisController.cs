// <copyright file="PlmAnalysisController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Plm.BomDiff;
using FatturaFacile.Application.Plm.Dictionary;
using FatturaFacile.Application.Plm.WhereUsed;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The PLM dictionary, where-used impact and BOM comparison, module "plm".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/plm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PlmAnalysisController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "plm";

    /// <summary>Reads the labels and values of the PLM screens.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dictionary", Name = "plm.dictionary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PlmDictionaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dictionary([FromQuery(Name = "locale")] string? locale, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPlmDictionaryQuery(locale), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.dictionary", "PLM dictionary", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads where an item is used and what is open on it.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="date">The effective date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("where-used/{itemId:guid}", Name = "plm.where_used.impact")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<WhereUsedImpactDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> WhereUsed(Guid itemId, [FromQuery(Name = "date")] string? date, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWhereUsedImpactQuery(itemId, date), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.where_used", "Where-used impact", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Compares two bills of materials with their costs.</summary>
    /// <param name="fromRevisionId">The older revision.</param>
    /// <param name="toRevisionId">The newer revision.</param>
    /// <param name="fromBomId">The older bill.</param>
    /// <param name="toBomId">The newer bill.</param>
    /// <param name="revisionId">The revision compared with its bill.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("bom-diff", Name = "plm.bom_diff")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BomDiffDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BomDiff([FromQuery(Name = "from_revision_id")] string? fromRevisionId, [FromQuery(Name = "to_revision_id")] string? toRevisionId, [FromQuery(Name = "from_bom_id")] string? fromBomId, [FromQuery(Name = "to_bom_id")] string? toBomId, [FromQuery(Name = "revision_id")] string? revisionId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBomDiffQuery(fromRevisionId, toRevisionId, fromBomId, toBomId, revisionId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.bom_diff", "BOM comparison", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
