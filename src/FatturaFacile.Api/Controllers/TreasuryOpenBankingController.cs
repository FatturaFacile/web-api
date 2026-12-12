// <copyright file="TreasuryOpenBankingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.OpenBanking;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Open banking (PSD2), module "treasury" (Laravel "OpenBankingController" and "OpenBankingSyncController"): the consents, the account
/// information, the payments and the statement pulls. Without a configured provider the calls answer 503.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/open-banking")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryOpenBankingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Reads the configured provider driver and whether it can be used.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status.</returns>
    [HttpGet("status", Name = "treasury.open-banking.status")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OpenBankingStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Status(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOpenBankingStatusQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lists the consents with their latest statement pull.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The consents.</returns>
    [HttpGet("consents", Name = "treasury.open-banking.consents.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OpenBankingConnectionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Consents(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOpenBankingConnectionsQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Asks the provider for access to an account. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The account.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the consent.</returns>
    [HttpPost("consents", Name = "treasury.open-banking.consents.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OpenBankingConsentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> StoreConsent([FromBody] JsonElement body, [FromServices] IValidator<CreateOpenBankingConsentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFlowsPayload.CreateConsentAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var consent = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.consent_stored", "Consent stored", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(consent, message));
    }

    /// <summary>Reads the balance and the movements of the consented account.</summary>
    /// <param name="id">The consent.</param>
    /// <param name="from">The first day, thirty days ago when left out.</param>
    /// <param name="to">The last day, today when left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account information.</returns>
    [HttpGet("consents/{id:guid}/account", Name = "treasury.open-banking.consents.account")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OpenBankingAccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Account(Guid id, [FromQuery] string? from, [FromQuery] string? to, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOpenBankingAccountQuery(id, from, to), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Pulls the booked movements of the account and stores them as a bank statement; movements already stored are skipped.
    /// </summary>
    /// <param name="id">The consent.</param>
    /// <param name="body">The optional period and reconciliation flag.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pull.</returns>
    [HttpPost("consents/{id:guid}/sync", Name = "treasury.open-banking.sync")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OpenBankingSyncRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Sync(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<SyncOpenBankingConsentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFlowsPayload.SyncAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.open_banking_synced", "Movements synchronised", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>Lists the latest statement pulls, the newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pulls.</returns>
    [HttpGet("sync-runs", Name = "treasury.open-banking.sync-runs")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OpenBankingSyncRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> SyncRuns(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOpenBankingSyncRunsQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Initiates a payment from a consented account. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The payment to initiate.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the payment.</returns>
    [HttpPost("payments", Name = "treasury.open-banking.payments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OpenBankingPaymentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> InitiatePayment([FromBody] JsonElement body, [FromServices] IValidator<InitiateOpenBankingPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFlowsPayload.InitiatePaymentAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var payment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.open_banking_payment_initiated", "Payment initiated", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(payment, message));
    }

    /// <summary>Shows a payment with its current status at the provider.</summary>
    /// <param name="id">The payment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment with its status.</returns>
    [HttpGet("payments/{id:guid}", Name = "treasury.open-banking.payments.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OpenBankingPaymentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ShowPayment(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new RefreshOpenBankingPaymentCommand(id), cancellationToken).ConfigureAwait(false)));
}
