// <copyright file="AiCopilotController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiCognitive;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Copilot;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The contextual ERP copilot: questions over the company data, drafts of customer e-mails and the rebuild of the knowledge index.
/// Questions and drafts follow the module "ai_copilot"; the index follows "ai_admin" (owners and administrators).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai/copilot")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiCopilotController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Asks the ERP copilot. An analytics question becomes a governed, parameterized, tenant-scoped query (the model never writes SQL);
    /// a knowledge question is answered from the company index with source citations. The "mode" is "auto" (default), "analytics" or
    /// "knowledge".
    /// </summary>
    /// <param name="body">The question and the mode.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("query", Name = "ai.copilot.query")]
    [ModuleAccess(AiCognitiveModule.Copilot)]
    [ProducesResponseType<ApiResponse<CopilotAnswerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Query([FromBody] JsonElement body, [FromServices] IValidator<QueryCopilotCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.QueryAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var answer = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.copilot_answered", "Copilot answer loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(answer, message));
    }

    /// <summary>
    /// Drafts a customer e-mail, a payment reminder or a quote cover letter in Swiss Italian, Swiss German, Swiss French, English or
    /// Italian from the facts the user gives. The draft is returned for review; nothing is sent.
    /// </summary>
    /// <param name="body">The purpose, the language, the facts and an optional instruction.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subject and the body.</returns>
    [HttpPost("drafts", Name = "ai.copilot.drafts")]
    [ModuleAccess(AiCognitiveModule.Copilot)]
    [ProducesResponseType<ApiResponse<DraftDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Draft([FromBody] JsonElement body, [FromServices] IValidator<GenerateDraftCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.DraftAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var draft = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.draft_generated", "Draft generated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(draft, message));
    }

    /// <summary>
    /// Rebuilds the knowledge index of the company (customers, suppliers, invoices, quotes and the Swiss and Italian fiscal rules).
    /// Unchanged chunks keep their vector. There is no queue worker in this API, so the index is embedded inside the request, which is
    /// answered with 202 Accepted and "queued": false. Owners and administrators only.
    /// </summary>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts of what was embedded, reused and removed.</returns>
    [HttpPost("index/rebuild", Name = "ai.copilot.index.rebuild")]
    [ModuleAccess(AiCognitiveModule.Admin, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IndexRebuildDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RebuildIndex(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RebuildIndexCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.RebuildIndexAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.index_rebuilt", "Index rebuilt.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }
}
