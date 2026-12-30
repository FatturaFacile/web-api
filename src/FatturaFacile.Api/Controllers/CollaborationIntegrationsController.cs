// <copyright file="CollaborationIntegrationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CollaborationWorkspace;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The administration of the connected workspaces and the log of the approval cards.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CollaborationWorkspaceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollaborationIntegrationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Chooses the channel that receives the alerts.</summary>
    /// <param name="id">The integration.</param>
    /// <param name="input">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed integration.</returns>
    [HttpPatch("integrations/{id:guid}", Name = "collaboration.workspace.integrations.update")]
    [ModuleAccess(CollaborationWorkspaceRoutes.AdministrationModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkspaceIntegrationDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateIntegrationInput input, CancellationToken cancellationToken)
    {
        var integration = await mediator.Send(new UpdateIntegrationCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration_workspace.messages.integration_updated", "Integration updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(integration, message));
    }

    /// <summary>Disconnects a workspace: tokens erased, pending cards closed.</summary>
    /// <param name="id">The integration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("integrations/{id:guid}", Name = "collaboration.workspace.integrations.destroy")]
    [ModuleAccess(CollaborationWorkspaceRoutes.AdministrationModule, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Disconnect(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DisconnectIntegrationCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the channels that can receive the alerts.</summary>
    /// <param name="id">The integration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The channels, or 502 when the platform cannot be reached.</returns>
    [HttpGet("integrations/{id:guid}/channels", Name = "collaboration.workspace.integrations.channels")]
    [ModuleAccess(CollaborationWorkspaceRoutes.AdministrationModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkspaceChannelDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Channels(Guid id, CancellationToken cancellationToken)
    {
        var channels = await mediator.Send(new ListWorkspaceChannelsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration_workspace.messages.channels_listed", "Channels loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(channels, message));
    }

    /// <summary>Checks that the stored credentials still work.</summary>
    /// <param name="id">The integration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The integration with its health.</returns>
    [HttpPost("integrations/{id:guid}/health-check", Name = "collaboration.workspace.integrations.health-check")]
    [ModuleAccess(CollaborationWorkspaceRoutes.AdministrationModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkspaceIntegrationDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> HealthCheck(Guid id, CancellationToken cancellationToken)
    {
        var integration = await mediator.Send(new CheckIntegrationHealthCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration_workspace.messages.health_checked", "Connection checked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(integration, message));
    }

    /// <summary>Lists the approval cards sent to Teams and Slack, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of cards. Filters: platform_type, card_state, recipient_user_id, from, to.</returns>
    [HttpGet("deliveries", Name = "collaboration.workspace.deliveries.index")]
    [ModuleAccess(CollaborationWorkspaceRoutes.AdministrationModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ApprovalCardDeliveryDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Deliveries(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var filter = new ApprovalCardFilter
        {
            PlatformType = query["platform_type"],
            CardState = query["card_state"],
            RecipientUserId = Guid.TryParse(query["recipient_user_id"], out var recipient) ? recipient : null,
            From = Day(query["from"]),
            To = Day(query["to"]),
        };
        var grid = GridRequestReader.Read(query);
        var result = await mediator.Send(new ListApprovalCardDeliveriesQuery(filter, grid), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("collaboration_workspace.messages.deliveries_listed", "Deliveries loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
}
