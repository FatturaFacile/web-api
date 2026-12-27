// <copyright file="CommunicationCampaignsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Communication;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Campaigns to the audience of a CRM segment, with scheduling and the send log.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CommunicationRoutes.Root + "/campaigns")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CommunicationCampaignsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the campaigns, latest first.</summary>
    /// <param name="status">Only in this state.</param>
    /// <param name="channel">Only of this channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of campaigns, or the values of a column.</returns>
    [HttpGet(Name = "communication.campaigns.index")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CampaignDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "channel")] string? channel,
        CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListCampaignsQuery(grid, status, channel), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("communication.messages.campaigns_listed", "Campaigns loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a draft campaign. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="input">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the campaign.</returns>
    [HttpPost(Name = "communication.campaigns.store")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CampaignDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] CampaignInput input, CancellationToken cancellationToken)
    {
        var campaign = await mediator.Send(new CreateCampaignCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.campaign_created", "Campaign created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(campaign, message));
    }

    /// <summary>Shows a campaign with its counters.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign.</returns>
    [HttpGet("{id:guid}", Name = "communication.campaigns.show")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<CampaignDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await mediator.Send(new GetCampaignQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(campaign, "communication.messages.campaign_loaded", "Campaign loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a draft or scheduled campaign; only the sent members change.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The members.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign.</returns>
    [HttpPut("{id:guid}", Name = "communication.campaigns.update")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CampaignDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] CampaignInput input, CancellationToken cancellationToken)
    {
        var campaign = await mediator.Send(new UpdateCampaignCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(campaign, "communication.messages.campaign_updated", "Campaign updated.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Removes a draft, scheduled or cancelled campaign.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpDelete("{id:guid}", Name = "communication.campaigns.destroy")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<bool>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await mediator.Send(new DeleteCampaignCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.campaign_deleted", "Campaign deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(deleted, message));
    }

    /// <summary>Counts whom the campaign would reach now and whom it would suppress; nothing is sent.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    [HttpGet("{id:guid}/preview", Name = "communication.campaigns.preview")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<CampaignPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(Guid id, CancellationToken cancellationToken)
    {
        var preview = await mediator.Send(new PreviewCampaignQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.campaign_previewed", "Audience calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>Lists the send log.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="status">Only with this outcome.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of recipients, or the values of a column.</returns>
    [HttpGet("{id:guid}/recipients", Name = "communication.campaigns.recipients")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CampaignRecipientDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Recipients(Guid id, [FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListCampaignRecipientsQuery(id, grid, status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("communication.messages.recipients_listed", "Recipients loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Schedules the campaign at a future time.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The time.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign.</returns>
    [HttpPost("{id:guid}/schedule", Name = "communication.campaigns.schedule")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CampaignDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Schedule(Guid id, [FromBody] ScheduleCampaignInput input, CancellationToken cancellationToken)
    {
        var campaign = await mediator.Send(new ScheduleCampaignCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(campaign, "communication.messages.campaign_scheduled", "Campaign scheduled.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends the campaign now. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign with its counters.</returns>
    [HttpPost("{id:guid}/send", Name = "communication.campaigns.send")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CampaignDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Send(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await mediator.Send(new SendCampaignCommand(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(campaign, "communication.messages.campaign_sent", "Campaign processed.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Cancels a draft or scheduled campaign.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign.</returns>
    [HttpPost("{id:guid}/cancel", Name = "communication.campaigns.cancel")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CampaignDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await mediator.Send(new CancelCampaignCommand(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(campaign, "communication.messages.campaign_cancelled", "Campaign cancelled.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync(CampaignDto campaign, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(campaign, message));
    }
}
