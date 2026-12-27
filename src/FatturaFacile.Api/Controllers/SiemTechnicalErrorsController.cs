// <copyright file="SiemTechnicalErrorsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Siem;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Siem;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The technical error log.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SiemRoutes.Security)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SiemTechnicalErrorsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Searches the technical errors, with the trend series.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The errors and the series.</returns>
    [HttpGet("technical-errors", Name = "siem.technical-errors.index")]
    [ModuleAccess(SiemRoutes.Module)]
    [ProducesResponseType<ApiResponse<TechnicalErrorSearchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var page = await mediator.Send(SiemQueries.TechnicalErrors(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await TextAsync("listed", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Data, message, page.Meta));
    }

    /// <summary>The correlated error timeline of one trace.</summary>
    /// <param name="traceId">The trace, 32 hexadecimal digits.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("technical-errors/trace/{traceId:length(32)}", Name = "siem.technical-errors.trace")]
    [ModuleAccess(SiemRoutes.Module)]
    [ProducesResponseType<ApiResponse<TraceTimelineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Trace(string traceId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTraceTimelineQuery(traceId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("listed", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("siem_access_logs.messages." + key, fallback, cancellationToken);
}
