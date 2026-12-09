// <copyright file="AiUsageAuditController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiCognitive.Audit;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The token and cost telemetry of the AI providers and the immutable audit trail (GeBüV / Olico, EU AI Act transparency). Owners and
/// administrators only (module "ai_admin").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai/usage-audit")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiUsageAuditController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reads the usage by provider and the audit trail (inferences, suggestions, confidence scores, citations and human decisions) of a
    /// period, the current month by default, with an optional verification of the hash chain ("verify_chain"). Filter the trail by "from",
    /// "to" and "event_type"; the grid protocol pages it.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The usage and the page of the audit trail, the newest first.</returns>
    [HttpGet("", Name = "ai.usage-audit")]
    [ModuleAccess(AiCognitiveModule.Admin)]
    [ProducesResponseType<ApiResponse<AiUsageAuditDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new GetUsageAuditQuery(GridRequestReader.Read(Request.Query), Query("from"), Query("to"), Query("event_type"), Query("verify_chain"));
        var listing = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (listing.Audit.IsValues)
        {
            return Ok(ApiResponse.Values(listing.Audit.Values!));
        }

        var page = listing.Audit.Page!;
        var data = new AiUsageAuditDto(listing.Period, listing.Usage, listing.Chain, page.Items);
        var message = await messages.TranslateAsync("ai_cognitive.messages.usage_audit_loaded", "AI usage and audit trail loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message, page.ToMeta()));
    }

    private string? Query(string name) => Request.Query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
}
