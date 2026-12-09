// <copyright file="AiInsightsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiCognitive;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Insights;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Predictive Insights and Anomaly Center. It follows the module "ai_review": reading the read roles, generating its write roles.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai/insights")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiInsightsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reads the cash flow projection with confidence bands, the customers by payment risk, and the open recommendations (cash alert,
    /// late payment, churn, reorder) and anomaly alerts. "horizon_days" (1 to 400) sets the days of the projection.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("", Name = "ai.insights.dashboard")]
    [ModuleAccess(AiCognitiveModule.Review)]
    [ProducesResponseType<ApiResponse<InsightsDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var query = new GetInsightsDashboardQuery(Query("horizon_days"), Query("status"), Query("kind"), Query("priority"));
        var dashboard = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.insights_loaded", "Predictive insights loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dashboard, message));
    }

    /// <summary>
    /// Generates the predictive recommendations and runs the anomaly scan of the last 30 days now. "with_anomaly_scan" (default true)
    /// switches the scan off.
    /// </summary>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts of what was found.</returns>
    [HttpPost("generate", Name = "ai.insights.generate")]
    [ModuleAccess(AiCognitiveModule.Review, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InsightCounts>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<GenerateInsightsCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.InsightsAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var counts = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.insights_generated", "Insights generated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(counts, message));
    }

    private string? Query(string name) => Request.Query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
}
