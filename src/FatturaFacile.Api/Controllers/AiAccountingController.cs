// <copyright file="AiAccountingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiCognitive;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Accounting;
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
/// The accounting copilot: a coding proposal for an unmapped transaction and the matches between bank movements and open invoices. The
/// proposals enter the review queue of the module "ai_review"; nothing is posted to the ledger.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
/// <param name="translator">The translator, for the message with a count.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai/accounting")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiAccountingController(ISender mediator, ResourceMessages messages, ITranslator translator) : ControllerBase
{
    /// <summary>
    /// Proposes the expense account, the VAT code (Swiss MWST or Italian IVA) and the cost center of an unmapped bank transaction or an
    /// expense receipt, only from the lists of the company: a code that is not in a list counts as no answer.
    /// </summary>
    /// <param name="body">The transaction.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestion; the open one when the same source was already analysed.</returns>
    [HttpPost("coding", Name = "ai.accounting.coding")]
    [ModuleAccess(AiCognitiveModule.Review, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SuggestionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Coding([FromBody] JsonElement body, [FromServices] IValidator<SuggestCodingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.CodingAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var suggestion = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.suggestion_created", "Suggestion created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(suggestion, message));
    }

    /// <summary>
    /// Proposes matches between the unmatched bank movements and the open invoices (exact, partial and grouped payments) by amount,
    /// payment reference, name similarity and semantic similarity. Each match enters the review queue; the body may be empty.
    /// </summary>
    /// <param name="body">The optional "limit" (1 to 500, default 200).</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions, one per movement with a match.</returns>
    [HttpPost("reconciliation", Name = "ai.accounting.reconciliation")]
    [ModuleAccess(AiCognitiveModule.Review, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SuggestionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconciliation(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<SuggestReconciliationCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.ReconciliationAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var found = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = found.Count };
        var message = await translator.TranslateAsync("ai_cognitive.messages.matches_proposed", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? $"{found.Count} matches proposed";
        return Ok(ApiResponse.Success(found, message));
    }
}
