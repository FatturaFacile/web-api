// <copyright file="AssociationFeeCampaignsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.FeeCampaigns;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The yearly membership fee run.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/nonprofit")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationFeeCampaignsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the fee campaigns (grid protocol).</summary>
    /// <param name="fiscalYear">The year filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("fee-campaigns", Name = "associations.nonprofit.fee-campaigns.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FeeCampaignDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "fiscal_year")] int? fiscalYear, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFeeCampaignsQuery(GridRequestReader.Read(Request.Query), fiscalYear), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.fee_campaigns_loaded", "Fee campaigns retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Prepares a fee campaign.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("fee-campaigns", Name = "associations.nonprofit.fee-campaigns.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FeeCampaignDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Store([FromBody] CreateAssociationFeeCampaignPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>What every member would be charged.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("fee-campaigns/preview", Name = "associations.nonprofit.fee-campaigns.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FeeCampaignPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Preview([FromBody] PreviewAssociationFeeCampaignPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return PreviewCoreAsync(payload, cancellationToken);
    }

    /// <summary>Progress, totals and collection rate of a campaign.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("fee-campaigns/{id:guid}", Name = "associations.nonprofit.fee-campaigns.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FeeCampaignSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFeeCampaignQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fee_campaign_loaded", "Fee campaign retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The fee of every member of a campaign.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("fee-campaigns/{id:guid}/items", Name = "associations.nonprofit.fee-campaigns.items")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FeeCampaignItemsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Items(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFeeCampaignItemsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fee_campaign_items_loaded", "Fee campaign items retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The payment notice of one member.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="item">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("fee-campaigns/{id:guid}/items/{item:guid}/notice", Name = "associations.nonprofit.fee-campaigns.notice")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Notice(Guid id, Guid item, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFeeNoticesQuery(id, item), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Every payment notice of a campaign as one PDF.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("fee-campaigns/{id:guid}/notices", Name = "associations.nonprofit.fee-campaigns.notices")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Notices(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFeeNoticesQuery(id, ItemId: null), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Charges again the fees that failed.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("fee-campaigns/{id:guid}/retry", Name = "associations.nonprofit.fee-campaigns.retry")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FeeCampaignDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Retry(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RetryFeeCampaignCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fee_campaign_retried", "Fee campaign processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Runs a campaign: charges every member.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("fee-campaigns/{id:guid}/start", Name = "associations.nonprofit.fee-campaigns.start")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FeeCampaignDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Start(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new StartFeeCampaignCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fee_campaign_started", "Fee campaign processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> StoreCoreAsync(CreateAssociationFeeCampaignPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateFeeCampaignCommand(payload.FiscalYear, payload.CampaignName, payload.BillingDate, payload.DueDate, payload.PaymentChannel, payload.IncludeOpenAmountDonationSlip ?? false, payload.MembershipTypeIds), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fee_campaign_created", "Fee campaign created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> PreviewCoreAsync(PreviewAssociationFeeCampaignPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PreviewFeeCampaignQuery(payload.FiscalYear, payload.DueDate, payload.MembershipTypeIds), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fee_campaign_previewed", "Preview retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
