// <copyright file="AiOrchestratorController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiOrchestrator;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiOrchestrator.Budget;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Connectivity;
using FatturaFacile.Application.AiOrchestrator.Dispatch;
using FatturaFacile.Application.AiOrchestrator.Policies;
using FatturaFacile.Application.AiOrchestrator.Rag;
using FatturaFacile.Application.AiOrchestrator.Residency;
using FatturaFacile.Application.AiOrchestrator.Telemetry;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The AI orchestrator of a company: the administration of the routing (the policy of every capability, the connection test, the data
/// residency mode, the monthly budget and the consumption telemetry, guarded by the module "ai_orchestrator": read for GET, write
/// otherwise), the dispatch of prompts and the RAG search (guarded by the module "ai_orchestrator_invoke") and the RAG indexing.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai-orchestrator")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiOrchestratorController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the routing policies of the company. The answer carries the capabilities, the ones still missing, the provider catalogue,
    /// the residency modes and the currencies as meta.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policies.</returns>
    [HttpGet("routing-policies", Name = "ai-orchestrator.routing-policies.index")]
    [ModuleAccess(AiOrchestratorModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RoutingPolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Policies(CancellationToken cancellationToken)
    {
        var overview = await mediator.Send(new ListRoutingPoliciesQuery(), cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["capabilities"] = overview.Capabilities,
            ["missing_capabilities"] = overview.MissingCapabilities,
            ["providers"] = overview.Providers,
            ["residency_modes"] = overview.ResidencyModes,
            ["currencies"] = overview.Currencies,
        };
        var message = await messages.TranslateAsync("ai_orchestrator.messages.listed", "AI routing policies loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(overview.Policies, message, meta));
    }

    /// <summary>
    /// Sends a prompt, or the texts to embed, to the model routed for a capability. The routing policy, the data residency mode, the
    /// monthly budget, the privacy guardrail and the failover apply, and the call is written to the telemetry. Send an
    /// "Idempotency-Key" header so that a retry does not call the model twice.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer with provider, model, tokens, cost and redaction count.</returns>
    [HttpPost("dispatch", Name = "ai-orchestrator.dispatch")]
    [ModuleAccess(AiOrchestratorModule.Invoke)]
    [ProducesResponseType<ApiResponse<DispatchResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status402PaymentRequired)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Dispatch([FromBody] JsonElement body, [FromServices] IValidator<DispatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiOrchestratorPayload.DispatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_orchestrator.messages.dispatched", "Prompt dispatched.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Indexes (or re-indexes) a business record for the RAG search: the text is cut into chunks, embedded and stored in place of the
    /// earlier chunks of the record. A chunk may require a permission, so that the search never shows it to a user who lacks it.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of chunks stored and the cost of the embeddings.</returns>
    [HttpPost("rag/embeddings/upsert", Name = "ai-orchestrator.rag.upsert")]
    [ModuleAccess(AiOrchestratorModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UpsertRagEmbeddingResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status402PaymentRequired)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> UpsertEmbeddings([FromBody] JsonElement body, [FromServices] IValidator<UpsertRagEmbeddingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiOrchestratorPayload.UpsertAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_orchestrator.messages.rag_indexed", "Record indexed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Ranks the records the caller may read by their similarity to a question. Owners and administrators read everything of the
    /// company; everybody else reads the chunks open to every member and those whose permission the membership grants.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ranked chunks.</returns>
    [HttpPost("rag/search", Name = "ai-orchestrator.rag.search")]
    [ModuleAccess(AiOrchestratorModule.Invoke)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RagHitDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status402PaymentRequired)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> SearchRag([FromBody] JsonElement body, [FromServices] IValidator<SearchRagQuery> validator, CancellationToken cancellationToken)
    {
        var query = await AiOrchestratorPayload.SearchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var hits = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_orchestrator.messages.rag_searched", "Knowledge searched.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(hits, message));
    }

    /// <summary>Configures the routing of one task capability.</summary>
    /// <param name="capability">The capability: ChatCopilot, DocumentVisionOcr, TextEmbeddingsRag, CodeAndFormulaGeneration or AnomalyClassification.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpPut("routing-policies/{capability:regex(^(ChatCopilot|DocumentVisionOcr|TextEmbeddingsRag|CodeAndFormulaGeneration|AnomalyClassification)$)}", Name = "ai-orchestrator.routing-policies.update")]
    [ModuleAccess(AiOrchestratorModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RoutingPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdatePolicy(string capability, [FromBody] JsonElement body, [FromServices] IValidator<ConfigureRoutingPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiOrchestratorPayload.PolicyAsync(capability, body, validator, cancellationToken).ConfigureAwait(false);
        var policy = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_orchestrator.messages.policy_saved", "AI routing policy saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }

    /// <summary>Tests the connection to the provider of a capability with the stored settings or the values being edited. Nothing is stored.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the handshake.</returns>
    [HttpPost("routing-policies/test-connectivity", Name = "ai-orchestrator.routing-policies.test")]
    [ModuleAccess(AiOrchestratorModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConnectivityResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TestConnectivity([FromBody] JsonElement body, [FromServices] IValidator<TestConnectivityCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiOrchestratorPayload.ConnectivityAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_orchestrator.messages.connectivity_tested", "Connection test completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sets the data residency mode of the company on the policy of every capability.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policies.</returns>
    [HttpPut("residency", Name = "ai-orchestrator.residency")]
    [ModuleAccess(AiOrchestratorModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RoutingPolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Residency([FromBody] JsonElement body, [FromServices] IValidator<SetResidencyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiOrchestratorPayload.ResidencyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var policies = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_orchestrator.messages.residency_saved", "Data residency mode saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policies, message));
    }

    /// <summary>Sets the monthly AI budget of the company on the policy of every capability.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policies.</returns>
    [HttpPut("budget-cap", Name = "ai-orchestrator.budget-cap")]
    [ModuleAccess(AiOrchestratorModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RoutingPolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BudgetCap([FromBody] JsonElement body, [FromServices] IValidator<SetBudgetCapCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiOrchestratorPayload.BudgetCapAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var policies = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_orchestrator.messages.budget_saved", "Monthly AI budget saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policies, message));
    }

    /// <summary>
    /// Reads the consumption, the cost and the privacy telemetry of the AI calls: totals, budget utilisation, the breakdown by
    /// capability, provider, model and status, and the daily trend. "from" and "to" (YYYY-MM-DD) bound the period; it defaults to the month.
    /// </summary>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("telemetry/consumption", Name = "ai-orchestrator.telemetry.consumption")]
    [ModuleAccess(AiOrchestratorModule.Name)]
    [ProducesResponseType<ApiResponse<ConsumptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Consumption([FromServices] IValidator<GetConsumptionQuery> validator, CancellationToken cancellationToken)
    {
        var query = await AiOrchestratorPayload.ConsumptionAsync(Request.Query, validator, cancellationToken).ConfigureAwait(false);
        var report = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_orchestrator.messages.consumption", "AI consumption and cost loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }
}
