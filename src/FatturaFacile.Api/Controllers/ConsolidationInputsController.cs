// <copyright file="ConsolidationInputsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The group-level inputs of the consolidation (Laravel "ConsolidationInputController", module "ledger"): the group account mappings and
/// the acquisitions of the members with their fair value adjustments and goodwill impairments, the intragroup dividends and the intragroup
/// transactions. Reads need the read level of the module,
/// every change the write level. Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/consolidation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ConsolidationInputsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the group account mappings of a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mappings.</returns>
    [HttpGet("groups/{id:guid}/account-mappings", Name = "general-ledger.consolidation.account-mappings.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsolidationAccountMappingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> IndexAccountMappings(Guid id, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListConsolidationAccountMappingsQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Maps an account of a member to an account of the group chart.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="body">The member, the account and the group account.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mapping.</returns>
    [HttpPost("groups/{id:guid}/account-mappings", Name = "general-ledger.consolidation.account-mappings.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsolidationAccountMappingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreAccountMapping(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateConsolidationAccountMappingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationInputPayload.ReadAccountMappingAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var mapping = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_account_mapping_created", "Account mapping created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(mapping, message));
    }

    /// <summary>
    /// Deletes a group account mapping.
    /// </summary>
    /// <param name="mappingId">The mapping identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("account-mappings/{mappingId:guid}", Name = "general-ledger.consolidation.account-mappings.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyAccountMapping(Guid mappingId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteConsolidationAccountMappingCommand(mappingId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_account_mapping_deleted", "Account mapping deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Lists the acquisitions of a group with their fair value adjustments and impairments.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The acquisitions.</returns>
    [HttpGet("groups/{id:guid}/acquisitions", Name = "general-ledger.consolidation.acquisitions.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsolidationAcquisitionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> IndexAcquisitions(Guid id, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListConsolidationAcquisitionsQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Records the acquisition of a member by the group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="body">The acquisition and its fair value adjustments.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The acquisition.</returns>
    [HttpPost("groups/{id:guid}/acquisitions", Name = "general-ledger.consolidation.acquisitions.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsolidationAcquisitionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreAcquisition(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateConsolidationAcquisitionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationInputPayload.ReadAcquisitionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var acquisition = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_acquisition_created", "Acquisition created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(acquisition, message));
    }

    /// <summary>
    /// Deletes an acquisition with its fair value adjustments and impairments.
    /// </summary>
    /// <param name="acquisitionId">The acquisition identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("acquisitions/{acquisitionId:guid}", Name = "general-ledger.consolidation.acquisitions.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyAcquisition(Guid acquisitionId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteConsolidationAcquisitionCommand(acquisitionId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_acquisition_deleted", "Acquisition deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Records an impairment of the goodwill of an acquisition.
    /// </summary>
    /// <param name="acquisitionId">The acquisition identifier.</param>
    /// <param name="body">The fiscal year and the amount.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The acquisition with its impairments.</returns>
    [HttpPost("acquisitions/{acquisitionId:guid}/impairments", Name = "general-ledger.consolidation.impairments.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsolidationAcquisitionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreImpairment(Guid acquisitionId, [FromBody] JsonElement body, [FromServices] IValidator<AddGoodwillImpairmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationInputPayload.ReadImpairmentAsync(acquisitionId, body, validator, cancellationToken).ConfigureAwait(false);
        var acquisition = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_impairment_created", "Goodwill impairment recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(acquisition, message));
    }

    /// <summary>
    /// Lists the intragroup dividends of a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The intragroup dividends.</returns>
    [HttpGet("groups/{id:guid}/intragroup-dividends", Name = "general-ledger.consolidation.intragroup-dividends.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntragroupDividendDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> IndexDividends(Guid id, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListIntragroupDividendsQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Records a dividend paid between two members of the group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="body">The payer, the receiver, the date, the amount and the two accounts.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dividend.</returns>
    [HttpPost("groups/{id:guid}/intragroup-dividends", Name = "general-ledger.consolidation.intragroup-dividends.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntragroupDividendDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreDividend(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateIntragroupDividendCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationInputPayload.ReadDividendAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.intragroup_dividend_created", "Intragroup dividend created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(created, message));
    }

    /// <summary>
    /// Deletes an intragroup dividend.
    /// </summary>
    /// <param name="dividendId">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("intragroup-dividends/{dividendId:guid}", Name = "general-ledger.consolidation.intragroup-dividends.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyDividend(Guid dividendId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteIntragroupDividendCommand(dividendId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.intragroup_dividend_deleted", "Intragroup dividend deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Lists the intragroup transactions of a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The intragroup transactions.</returns>
    [HttpGet("groups/{id:guid}/intragroup-transactions", Name = "general-ledger.consolidation.intragroup-transactions.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntragroupTransactionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> IndexTransactions(Guid id, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListIntragroupTransactionsQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Records a sale of inventory or of a fixed asset between two members of the group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="body">The sellers and buyer, the asset, the amounts and the accounts.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transaction.</returns>
    [HttpPost("groups/{id:guid}/intragroup-transactions", Name = "general-ledger.consolidation.intragroup-transactions.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntragroupTransactionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreTransaction(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateIntragroupTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationInputPayload.ReadTransactionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.intragroup_transaction_created", "Intragroup transaction created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(created, message));
    }

    /// <summary>
    /// Deletes an intragroup transaction.
    /// </summary>
    /// <param name="transactionId">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("intragroup-transactions/{transactionId:guid}", Name = "general-ledger.consolidation.intragroup-transactions.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyTransaction(Guid transactionId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteIntragroupTransactionCommand(transactionId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.intragroup_transaction_deleted", "Intragroup transaction deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
