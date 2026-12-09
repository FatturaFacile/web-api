// <copyright file="AcademyLearningController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Academy.Help;
using FatturaFacile.Application.Academy.Learning;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Contextual help, learning tracks, missions and the progress of the caller.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/academy")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AcademyLearningController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the help of an ERP screen.</summary>
    /// <param name="route">The route of the screen.</param>
    /// <param name="locale">The requested language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The article in the first language of the fallback chain that has one.</returns>
    [HttpGet("contextual-help", Name = "academy.contextual-help")]
    [ModuleAccess(AcademyModule.Name)]
    [ProducesResponseType<ApiResponse<ContextualHelpDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ContextualHelp([FromQuery] string? route, [FromQuery] string? locale, CancellationToken cancellationToken) =>
        await SuccessAsync(await mediator.Send(new GetContextualHelpQuery(route, locale), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the learning tracks with the progress of the caller.</summary>
    /// <param name="locale">The requested language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracks.</returns>
    [HttpGet("tracks", Name = "academy.tracks.index")]
    [ModuleAccess(AcademyModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AcademyTrackDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Tracks([FromQuery] string? locale, CancellationToken cancellationToken) =>
        await SuccessAsync(await mediator.Send(new ListAcademyTracksQuery(locale), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Gets a learning track with the progress of the caller.</summary>
    /// <param name="trackId">The track.</param>
    /// <param name="locale">The requested language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The track with its missions.</returns>
    [HttpGet("tracks/{trackId:guid}", Name = "academy.tracks.show")]
    [ModuleAccess(AcademyModule.Name)]
    [ProducesResponseType<ApiResponse<AcademyTrackDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Track(Guid trackId, [FromQuery] string? locale, CancellationToken cancellationToken) =>
        await SuccessAsync(await mediator.Send(new GetAcademyTrackQuery(trackId, locale), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Gets the total experience points, badges and track progress of the caller.</summary>
    /// <param name="locale">The requested language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The progress.</returns>
    [HttpGet("progress", Name = "academy.progress")]
    [ModuleAccess(AcademyModule.Name)]
    [ProducesResponseType<ApiResponse<AcademyProgressDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Progress([FromQuery] string? locale, CancellationToken cancellationToken) =>
        await SuccessAsync(await mediator.Send(new GetAcademyProgressQuery(locale), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Starts a mission. Missions that work on ERP data need a sandbox tenant.</summary>
    /// <param name="missionId">The mission.</param>
    /// <param name="locale">The requested language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The progress on the mission.</returns>
    [HttpPost("missions/{missionId:guid}/start", Name = "academy.missions.start")]
    [ModuleAccess(AcademyModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MissionProgressDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StartMission(Guid missionId, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var progress = await mediator.Send(new StartAcademyMissionCommand(missionId, locale), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("academy.messages.mission_started", "Mission started", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(progress, message));
    }

    /// <summary>Reports whether a started mission has been completed by the activity in the sandbox.</summary>
    /// <param name="missionId">The mission.</param>
    /// <param name="locale">The requested language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The progress on the mission.</returns>
    [HttpPost("missions/{missionId:guid}/verify-step", Name = "academy.missions.verify-step")]
    [ModuleAccess(AcademyModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MissionProgressDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> VerifyStep(Guid missionId, [FromQuery] string? locale, CancellationToken cancellationToken) =>
        await SuccessAsync(await mediator.Send(new VerifyAcademyMissionStepQuery(missionId, locale), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<IActionResult> SuccessAsync<T>(T data, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("academy.messages.loaded", "Success", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
