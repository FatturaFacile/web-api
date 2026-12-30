// <copyright file="OmnichannelAccountsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.OmnichannelMessaging;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Controllers;

/// <summary>The messaging accounts of the tenant.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="options">The messaging options.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OmnichannelRoutes.Root + "/accounts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OmnichannelAccountsController(ISender mediator, IOptions<OmnichannelOptions> options, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 50;

    /// <summary>Lists the accounts, without their secrets.</summary>
    /// <param name="channelType">Only this channel type.</param>
    /// <param name="isActive">Only active or inactive ones.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of accounts, or the values of a column.</returns>
    [HttpGet(Name = "omnichannel.accounts.index")]
    [ModuleAccess(OmnichannelRoutes.AdminModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OmniAccountDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery(Name = "channel_type")] string? channelType, [FromQuery(Name = "is_active")] bool? isActive, CancellationToken cancellationToken)
    {
        var query = new ListOmniAccountsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), channelType, isActive);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var page = result.Page!;
        var shown = new GridPagedResult<OmniAccountDto>([.. page.Items.Select(WithWebhookUrl)], page.Total, page.CurrentPage, page.PerPage);
        var message = await messages.TranslateAsync("omnichannel.messages.accounts_listed", "Accounts loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(shown, message));
    }

    /// <summary>Connects an account and gives it the standard templates.</summary>
    /// <param name="input">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the account.</returns>
    [HttpPost(Name = "omnichannel.accounts.store")]
    [ModuleAccess(OmnichannelRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniAccountDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] OmniAccountInput input, CancellationToken cancellationToken)
    {
        var account = await mediator.Send(new CreateOmniAccountCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.account_created", "Messaging account connected.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(WithWebhookUrl(account), message));
    }

    /// <summary>Shows an account.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    [HttpGet("{id:guid}", Name = "omnichannel.accounts.show")]
    [ModuleAccess(OmnichannelRoutes.AdminModule)]
    [ProducesResponseType<ApiResponse<OmniAccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var account = await mediator.Send(new GetOmniAccountQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.account_loaded", "Account loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithWebhookUrl(account), message));
    }

    /// <summary>Changes an account; an empty credential keeps the stored secret.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The members to change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    [HttpPut("{id:guid}", Name = "omnichannel.accounts.update")]
    [ModuleAccess(OmnichannelRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniAccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] OmniAccountInput input, CancellationToken cancellationToken)
    {
        var account = await mediator.Send(new UpdateOmniAccountCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.account_updated", "Messaging account updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithWebhookUrl(account), message));
    }

    /// <summary>Removes an account.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success.</returns>
    [HttpDelete("{id:guid}", Name = "omnichannel.accounts.destroy")]
    [ModuleAccess(OmnichannelRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteOmniAccountCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.account_deleted", "Messaging account removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Checks the credentials at the provider, and registers the Telegram callback on request.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("{id:guid}/test-connection", Name = "omnichannel.accounts.test-connection")]
    [ModuleAccess(OmnichannelRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniConnectionResponse>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> TestConnection(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OmniConnectionBody? body, CancellationToken cancellationToken)
    {
        var command = new TestOmniAccountCommand(id, body?.RegisterWebhook ?? false, OmnichannelRoutes.PublicBase(options.Value.PublicBaseUrl, Request));
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = result.Ok
            ? await messages.TranslateAsync("omnichannel.messages.connection_ok", "Connection successful.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("omnichannel.messages.connection_failed", "Connection failed", cancellationToken).ConfigureAwait(false) + ": " + result.Error;
        return Ok(ApiResponse.Success(new OmniConnectionResponse(result.Ok, message), message));
    }

    private OmniAccountDto WithWebhookUrl(OmniAccountDto account) =>
        account with { WebhookUrl = OmniWebhookAddress.For(OmnichannelRoutes.PublicBase(options.Value.PublicBaseUrl, Request), account.ChannelType, account.Id) };
}
