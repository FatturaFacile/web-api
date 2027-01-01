// <copyright file="CrmLeadSourcesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.LeadAdmin;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Where leads come from: sources and web-to-lead addresses, with their credentials.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmLeadSourcesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";
    private const string Resource = "lead_source";

    /// <summary>Lists the lead sources.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sources.</returns>
    [HttpGet("lead-sources")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListSources(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmLeadSourcesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Select(WithUrls).ToList(), message));
    }

    /// <summary>Reads a lead source.</summary>
    /// <param name="id">The source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the source.</returns>
    [HttpGet("lead-sources/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowSource(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmLeadSourcesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithUrls(result[0]), message));
    }

    /// <summary>Creates a lead source; its credentials are shown once.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The source.</returns>
    [HttpPost("lead-sources")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("webhook_secret")]
    [RedactStoredResponse("api_key")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreSource([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmLeadSourceCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/lead-sources/{result.Id}", ApiResponse.Success(WithUrls(result), message));
    }

    /// <summary>Changes a lead source.</summary>
    /// <param name="id">The source.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the source.</returns>
    [HttpPut("lead-sources/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateSource(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmLeadSourceCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithUrls(result), message));
    }

    /// <summary>Deletes a lead source.</summary>
    /// <param name="id">The source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("lead-sources/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroySource(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmLeadSourceCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Replaces the credentials of a lead source.</summary>
    /// <param name="id">The source.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The source with the new credentials.</returns>
    [HttpPost("lead-sources/{id:guid}/rotate-secret")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("webhook_secret")]
    [RedactStoredResponse("api_key")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RotateSourceSecret(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<RotateCrmLeadSourceSecretCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithUrls(result), message));
    }

    /// <summary>Lists the web-to-lead addresses.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The addresses.</returns>
    [HttpGet("lead-webhooks")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListWebhooks(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmLeadWebhooksQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(new { data = result.Select(WithUrl).ToList() });
    }

    /// <summary>Creates a web-to-lead address; its secret is shown once.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The address.</returns>
    [HttpPost("lead-webhooks")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("secret")]
    [ProducesResponseType<CrmLeadWebhookDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreWebhook([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<CreateCrmLeadWebhookCommand>(body), cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/lead-webhooks/{result.Id}", WithUrl(result));
    }

    /// <summary>Replaces the secret of a web-to-lead address.</summary>
    /// <param name="id">The address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The address with the new secret.</returns>
    [HttpPost("lead-webhooks/{id:guid}/rotate-secret")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("secret")]
    [ProducesResponseType<CrmLeadWebhookDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RotateWebhookSecret(Guid id, CancellationToken cancellationToken) =>
        Ok(WithUrl(await mediator.Send(new RotateCrmLeadWebhookSecretCommand(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Deletes a web-to-lead address.</summary>
    /// <param name="id">The address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("lead-webhooks/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyWebhook(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmLeadWebhookCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private string Root() => $"{Request.Scheme}://{Request.Host}{Request.PathBase}";

    private CrmLeadSourceDetailDto WithUrls(CrmLeadSourceDetailDto source) => source with
    {
        WebhookUrl = $"{Root()}/api/v1/webhooks/crm/leads/{source.Id}",
        EventsWebhookUrl = $"{Root()}/api/v1/webhooks/crm/leads/{source.Id}/events",
    };

    private CrmLeadWebhookDto WithUrl(CrmLeadWebhookDto webhook) => webhook with { Url = $"{Root()}/api/v1/webhooks/leads/{webhook.Token}" };
}
