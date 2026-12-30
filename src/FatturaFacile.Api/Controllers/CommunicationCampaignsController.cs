// <copyright file="CommunicationCampaignsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Communication;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Campaigns to the audience of a CRM segment or to their own recipient list (mail merge), with scheduling and the send log.
/// Nothing is sent without a send, schedule or test call.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CommunicationRoutes.Root + "/campaigns")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CommunicationCampaignsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaxListRequestBytes = 3 * 1024 * 1024;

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

    /// <summary>Reads a recipient list from CSV text or pasted cells; nothing is stored.</summary>
    /// <param name="input">The list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fields, the number of recipients and the refused rows.</returns>
    [HttpPost("list/parse", Name = "communication.campaigns.list.parse")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [NeverStoreRequest]
    [RequestSizeLimit(MaxListRequestBytes)]
    [ProducesResponseType<ApiResponse<CampaignListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ParseList([FromBody] CampaignListInput input, CancellationToken cancellationToken)
    {
        var list = await mediator.Send(new ParseCampaignListQuery(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.list_read", "List read.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, message));
    }

    /// <summary>Stores the recipient list of a draft or scheduled e-mail campaign.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="input">The list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored list.</returns>
    [HttpPut("{id:guid}/list", Name = "communication.campaigns.list.update")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [NeverStoreRequest]
    [RequestSizeLimit(MaxListRequestBytes)]
    [ProducesResponseType<ApiResponse<CampaignListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SaveList(Guid id, [FromBody] CampaignListInput input, CancellationToken cancellationToken)
    {
        var list = await mediator.Send(new SaveCampaignListCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.list_saved", "Recipient list saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, message));
    }

    /// <summary>Shows the recipient list of a campaign.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    [HttpGet("{id:guid}/list", Name = "communication.campaigns.list.show")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<CampaignListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ShowList(Guid id, CancellationToken cancellationToken)
    {
        var list = await mediator.Send(new GetCampaignListQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.list_read", "List read.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, message));
    }

    /// <summary>Removes the recipient list; the campaign goes back to a segment audience.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign without its list.</returns>
    [HttpDelete("{id:guid}/list", Name = "communication.campaigns.list.destroy")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CampaignDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ClearList(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await mediator.Send(new ClearCampaignListCommand(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(campaign, "communication.messages.campaign_updated", "Campaign updated.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows the message one recipient of the list would receive; nothing is sent.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="position">The position of the recipient, from zero.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message.</returns>
    [HttpGet("{id:guid}/message", Name = "communication.campaigns.message")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<CampaignMessageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Message(Guid id, [FromQuery(Name = "position")] int? position, CancellationToken cancellationToken)
    {
        var written = await mediator.Send(new GetCampaignMessageQuery(id, position ?? 0), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.message_previewed", "Message written.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(written, message));
    }

    /// <summary>Sends the message of one recipient to the signed-in user, as a test; the recipient receives nothing.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="input">The recipient the message is written for; the first one when omitted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delivery attempt.</returns>
    [HttpPost("{id:guid}/test", Name = "communication.campaigns.test")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeliveryLogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Test(Guid id, [FromBody] CampaignTestInput? input, CancellationToken cancellationToken)
    {
        var delivery = await mediator.Send(new SendCampaignTestCommand(id, input?.Position ?? 0), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.test_sent", "Test message processed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(delivery, message));
    }

    private async Task<IActionResult> AnswerAsync(CampaignDto campaign, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(campaign, message));
    }
}
