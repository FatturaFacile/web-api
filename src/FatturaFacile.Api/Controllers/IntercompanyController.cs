// <copyright file="IntercompanyController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Intercompany;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Intercompany accounting of a consolidation group: settings, party links, period rates, mirror postings and payment sync. The active
/// tenant owns the group and the user must reach every entity in it.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intercompany")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntercompanyController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "intercompany";
    private const string CsrfCategory = "Security";
    private const string CsrfRule = "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)";
    private const string CsrfReason = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.";

    /// <summary>The codes of the module.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("lookups", Name = "intercompany.lookups")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyLookupsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Lookups(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntercompanyLookupsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The settings of a group, created with the defaults on first read.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("groups/{groupId:guid}/settings", Name = "intercompany.settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanySettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Settings(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntercompanySettingsQuery(groupId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the settings of a group.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("groups/{groupId:guid}/settings", Name = "intercompany.settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanySettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> UpdateSettings(Guid groupId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateIntercompanySettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.SettingsAsync(groupId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("settingsSaved", "Settings updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The party links of a group.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("groups/{groupId:guid}/party-links", Name = "intercompany.party-links.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntercompanyPartyLinkDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PartyLinks(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListIntercompanyPartyLinksQuery(groupId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a party link.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("groups/{groupId:guid}/party-links", Name = "intercompany.party-links.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyPartyLinkDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> CreatePartyLink(Guid groupId, [FromBody] JsonElement body, [FromServices] IValidator<CreateIntercompanyPartyLinkCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.PartyLinkAsync(groupId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("partyLinkCreated", "Party link created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Removes a party link.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("party-links/{id:guid}", Name = "intercompany.party-links.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> DeletePartyLink(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteIntercompanyPartyLinkCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("partyLinkDeleted", "Party link removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>The fixed rates, filtered by "currency", "rate_type" and "period_end".</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("groups/{groupId:guid}/period-rates", Name = "intercompany.period-rates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntercompanyPeriodRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PeriodRates(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(IntercompanyPayload.PeriodRates(groupId, Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Fixes a rate of a period end.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("groups/{groupId:guid}/period-rates", Name = "intercompany.period-rates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyPeriodRateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> SavePeriodRate(Guid groupId, [FromBody] JsonElement body, [FromServices] IValidator<SaveIntercompanyPeriodRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.PeriodRateAsync(groupId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("periodRateSaved", "Rate saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Removes a fixed rate.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("period-rates/{id:guid}", Name = "intercompany.period-rates.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> DeletePeriodRate(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteIntercompanyPeriodRateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("periodRateDeleted", "Rate removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>The transactions of a group, with the totals of the group in "meta.summary".</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("groups/{groupId:guid}/transactions", Name = "intercompany.transactions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntercompanyTransactionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transactions(Guid groupId, CancellationToken cancellationToken)
    {
        var page = await mediator.Send(IntercompanyPayload.Transactions(groupId, Request.Query), cancellationToken).ConfigureAwait(false);
        if (page.Result.IsValues)
        {
            return Ok(ApiResponse.Values(page.Result.Values!));
        }

        var rows = page.Result.Page!;
        var meta = new Dictionary<string, object?>(rows.ToMeta(), StringComparer.Ordinal) { ["summary"] = page.Summary };
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows.Items, message, meta));
    }

    /// <summary>Mirrors the posted documents that have no link yet. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("groups/{groupId:guid}/transactions/scan", Name = "intercompany.transactions.scan")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyScanResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Scan(Guid groupId, [FromBody] JsonElement body, [FromServices] IValidator<ScanIntercompanyTransactionsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.ScanAsync(groupId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("scanned", "Scan completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>A transaction with its log.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("transactions/{id:guid}", Name = "intercompany.transactions.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyTransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transaction(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntercompanyTransactionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates or retries the mirror of a transaction.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("transactions/{id:guid}/mirror", Name = "intercompany.transactions.mirror")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyTransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Mirror(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MirrorIntercompanyTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.MirrorAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("mirrored", "Mirror applied.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Posts a draft mirror.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("transactions/{id:guid}/confirm", Name = "intercompany.transactions.confirm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyTransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Confirm(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ConfirmIntercompanyTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.ConfirmAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("confirmed", "Mirror confirmed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reverses the mirror of a transaction.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("transactions/{id:guid}/reverse", Name = "intercompany.transactions.reverse")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyTransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Reverse(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReverseIntercompanyTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.ReverseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("reversed", "Mirror reversed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Carries the payment of the source document to its mirror.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("transactions/{id:guid}/sync-payment", Name = "intercompany.transactions.sync-payment")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyTransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> SyncPayment(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SyncIntercompanyPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.SyncPaymentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("paymentSynced", "Payment synchronised.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("intercompany.message." + key, fallback, cancellationToken);
}
