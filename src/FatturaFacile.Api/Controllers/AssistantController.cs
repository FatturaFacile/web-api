// <copyright file="AssistantController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Assistant;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Assistant.Commands;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Application.Assistant.Queries;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// HTTP endpoints of the Assistant module: natural-language questions over a closed read-only catalogue,
/// permitted catalogue listing, and tenant question logs for owners and administrators.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/assistant")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssistantController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module key guarding the assistant endpoints.
    /// </summary>
    public const string Module = "assistant";

    /// <summary>
    /// Answers a natural-language question from the fixed catalogue.
    /// </summary>
    /// <param name="body">The question and optional thread_id.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer or the reason why none was returned.</returns>
    [HttpPost("ask", Name = "assistant.ask")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AssistantAnswerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ask(
        [FromBody] JsonElement body,
        [FromServices] IValidator<AskAssistantCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await AssistantPayload.AskAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var answer = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assistant.message.answered", "Answer retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(answer, message));
    }

    /// <summary>
    /// Lists the catalogue queries that the caller's role is permitted to run.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The permitted catalogue entries.</returns>
    [HttpGet("catalogue", Name = "assistant.catalogue")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssistantCatalogueEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Catalogue(CancellationToken cancellationToken)
    {
        var entries = await mediator.Send(new GetAssistantCatalogueQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assistant.message.catalogue_loaded", "Catalogue retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(entries, message));
    }

    /// <summary>
    /// Lists the questions asked in the active tenant, latest first. Owners and administrators only.
    /// </summary>
    /// <param name="outcome">Optional outcome filter.</param>
    /// <param name="userId">Optional user identifier filter.</param>
    /// <param name="from">Optional start date filter (yyyy-MM-dd).</param>
    /// <param name="to">Optional end date filter (yyyy-MM-dd).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paginated question logs.</returns>
    [HttpGet("logs", Name = "assistant.logs")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssistantLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Logs(
        [FromQuery] string? outcome,
        [FromQuery(Name = "user_id")] string? userId,
        [FromQuery] string? from,
        [FromQuery] string? to,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ListAssistantLogsQuery(GridRequestReader.Read(Request.Query), outcome, userId, from, to),
            cancellationToken).ConfigureAwait(false);

        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("assistant.message.logs_loaded", "Questions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
