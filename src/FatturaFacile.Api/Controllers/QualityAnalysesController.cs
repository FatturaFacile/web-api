// <copyright file="QualityAnalysesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quality;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.Analyses;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Root cause analyses of the non-conformities (5 Whys, Ishikawa, 8D).</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityAnalysesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    /// <summary>Lists the analyses of a non-conformity.</summary>
    /// <param name="id">The non-conformity.</param>
    /// <param name="method">The method filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The analyses.</returns>
    [HttpGet("nonconformities/{id:guid}/analyses", Name = "quality.analyses.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RcaAnalysisDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, [FromQuery] string? method, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRcaAnalysesQuery(id, method), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.analyses", "Root cause analyses", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Opens an analysis.</summary>
    /// <param name="id">The non-conformity.</param>
    /// <param name="body">The analysis.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the analysis.</returns>
    [HttpPost("nonconformities/{id:guid}/analyses", Name = "quality.analyses.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RcaAnalysisDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateRcaAnalysisCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityAnalysisPayload.CreationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Gets an analysis.</summary>
    /// <param name="analysisId">The analysis.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the analysis.</returns>
    [HttpGet("analyses/{analysisId:guid}", Name = "quality.analyses.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RcaAnalysisDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid analysisId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRcaAnalysisQuery(analysisId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.analysis", "Root cause analysis", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes an analysis.</summary>
    /// <param name="analysisId">The analysis.</param>
    /// <param name="body">The changes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the analysis.</returns>
    [HttpPut("analyses/{analysisId:guid}", Name = "quality.analyses.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RcaAnalysisDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid analysisId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRcaAnalysisCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityAnalysisPayload.ChangeAsync(analysisId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Concludes an analysis with its root cause.</summary>
    /// <param name="analysisId">The analysis.</param>
    /// <param name="body">The optional root cause.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the analysis.</returns>
    [HttpPost("analyses/{analysisId:guid}/conclude", Name = "quality.analyses.conclude")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RcaAnalysisDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Conclude(Guid analysisId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ConcludeRcaAnalysisCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityAnalysisPayload.ConclusionAsync(analysisId, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Removes an analysis that no action refers to.</summary>
    /// <param name="analysisId">The analysis.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("analyses/{analysisId:guid}", Name = "quality.analyses.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid analysisId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRcaAnalysisCommand(analysisId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private Task<string> SavedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("quality.message.analysis_saved", "Analysis saved", cancellationToken);
}
