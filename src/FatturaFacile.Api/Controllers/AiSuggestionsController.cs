// <copyright file="AiSuggestionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiCognitive;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Cognitive Review Workbench: the queue of AI suggestions that a person approves, edits or rejects, and the extraction of a draft
/// from unstructured text. Reading follows the read roles of the module "ai_review"; extracting, approving and rejecting its write roles.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai/suggestions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiSuggestionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the workbench queue: the open suggestions (pending and failed), the most urgent first, with the count of open items per kind
    /// in "meta.open_by_kind". Filter by "status", "kind" and "priority"; the grid protocol pages, sorts and filters.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "ai.suggestions.index")]
    [ModuleAccess(AiCognitiveModule.Review)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SuggestionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListSuggestionsQuery(GridRequestReader.Read(Request.Query), Query("status"), Query("kind"), Query("priority"));
        var page = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (page.Result.IsValues)
        {
            return Ok(ApiResponse.Values(page.Result.Values!));
        }

        var meta = new Dictionary<string, object?>(page.Result.Page!.ToMeta(), StringComparer.Ordinal) { ["open_by_kind"] = page.OpenByKind };
        var message = await messages.TranslateAsync("ai_cognitive.messages.suggestions_listed", "AI suggestions loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Result.Page.Items, message, meta));
    }

    /// <summary>Reads a suggestion with the source text, the proposed ERP action, the field confidences and the reasoning.</summary>
    /// <param name="id">The suggestion.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestion, whatever its status.</returns>
    [HttpGet("{id:guid}", Name = "ai.suggestions.show")]
    [ModuleAccess(AiCognitiveModule.Review)]
    [ProducesResponseType<ApiResponse<SuggestionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var suggestion = await mediator.Send(new GetSuggestionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.suggestion_loaded", "AI suggestion loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(suggestion, message));
    }

    /// <summary>
    /// Reads an unstructured text (customer e-mail, RFQ, supplier delivery note, support message) into a draft sales quote, purchase
    /// order, support ticket or contact with field level confidences. The draft is executed at once when the company policy allows it,
    /// otherwise it enters the review queue. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The text and its source.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestion.</returns>
    [HttpPost("extract", Name = "ai.suggestions.extract")]
    [ModuleAccess(AiCognitiveModule.Review, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SuggestionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Extract([FromBody] JsonElement body, [FromServices] IValidator<ExtractSuggestionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.ExtractAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var suggestion = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.suggestion_created", "Suggestion created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(suggestion, message));
    }

    /// <summary>
    /// Approves a suggestion as proposed, or with the corrected payload (Edit and Approve). The ERP record is created through the same
    /// commands the rest of the API uses; an incomplete proposal is refused with a readable reason and stays in the queue.
    /// </summary>
    /// <param name="id">The suggestion.</param>
    /// <param name="body">The body, which may be empty: "edited_payload" and "feedback".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved suggestion.</returns>
    [HttpPost("{id:guid}/approve", Name = "ai.suggestions.approve")]
    [ModuleAccess(AiCognitiveModule.Review, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SuggestionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ApproveSuggestionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.ApproveAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var suggestion = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.suggestion_approved", "Suggestion approved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(suggestion, message));
    }

    /// <summary>Rejects a suggestion with a feedback reason, which is kept for the feedback loop and the audit trail.</summary>
    /// <param name="id">The suggestion.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rejected suggestion.</returns>
    [HttpPost("{id:guid}/reject", Name = "ai.suggestions.reject")]
    [ModuleAccess(AiCognitiveModule.Review, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SuggestionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectSuggestionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.RejectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var suggestion = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.suggestion_rejected", "Suggestion rejected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(suggestion, message));
    }

    private string? Query(string name) => Request.Query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
}
