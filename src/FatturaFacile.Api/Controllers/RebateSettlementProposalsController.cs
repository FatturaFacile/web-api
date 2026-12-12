// <copyright file="RebateSettlementProposalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Rebates;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Proposals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The settlement proposals of the supplier rebates, module "rebates" (Laravel "SettlementProposalController"): the open accruals of a
/// supplier agreement are gathered in a proposal with its analytical breakdown, which follows the workflow draft, pending approval,
/// approved, settled (or cancelled).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rebates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RebateSettlementProposalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the settlement proposals, the latest first, with their agreement in brief and their breakdown.</summary>
    /// <param name="agreementId">The agreement to keep.</param>
    /// <param name="status">The status to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of proposals, or the distinct values of a column.</returns>
    [HttpGet("settlement-proposals", Name = "rebates.settlement-proposals.index")]
    [ModuleAccess(RebateAgreementsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RebateSettlementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "agreement_id")] string? agreementId, [FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRebateSettlementProposalsQuery(GridRequestReader.Read(Request.Query), agreementId, status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("rebates.messages.proposals_retrieved", "Settlement proposals", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows a settlement proposal with its agreement, its breakdown and its accruals.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal as it is now.</returns>
    [HttpGet("settlement-proposals/{id:guid}", Name = "rebates.settlement-proposals.show")]
    [ModuleAccess(RebateAgreementsController.Module)]
    [ProducesResponseType<ApiResponse<RebateSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var proposal = await mediator.Send(new GetRebateSettlementProposalQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.proposal_retrieved", "Settlement proposal retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proposal, message));
    }

    /// <summary>
    /// Proposes the settlement of the open accruals of a supplier agreement as a draft: "execution_mode" is "credit_note_request",
    /// "charge_invoice" or "ap_set_off" (which needs "passive_invoice_id", an invoice of the supplier whose open balance covers the rebate);
    /// the "tax_rate" is required unless it is a set-off. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The proposal.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the proposal.</returns>
    [HttpPost("agreements/{id:guid}/settlement-proposals", Name = "rebates.agreements.settlement-proposals.store")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateSettlementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ProposeRebateSettlementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RebatesPayload.ProposeSettlementAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var proposal = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.proposal_created", "Settlement proposal created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(proposal, message));
    }

    /// <summary>Submits a draft proposal for approval. Send the "version" you read to detect concurrent changes.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional JSON body: "version".</param>
    /// <returns>The proposal as it is now.</returns>
    [HttpPost("settlement-proposals/{id:guid}/submit", Name = "rebates.settlement-proposals.submit")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, [FromServices] IValidator<SubmitRebateSettlementCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var proposal = await mediator.Send(RebatesPayload.SubmitSettlement(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.proposal_submitted", "Settlement proposal submitted for approval", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proposal, message));
    }

    /// <summary>Approves a proposal that is pending approval. Send the "version" you read to detect concurrent changes.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional JSON body: "version".</param>
    /// <returns>The proposal as it is now.</returns>
    [HttpPost("settlement-proposals/{id:guid}/approve", Name = "rebates.settlement-proposals.approve")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, [FromServices] IValidator<ApproveRebateSettlementCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var proposal = await mediator.Send(RebatesPayload.ApproveSettlement(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.proposal_approved", "Settlement proposal approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proposal, message));
    }

    /// <summary>
    /// Executes an approved proposal: a credit note request is only recorded, a charge invoice is issued to the supplier, a set-off adds the
    /// amount to what was paid of the supplier invoice (with "payables_account_id", and "vat_account_id" when there is VAT, it is also
    /// booked in the ledger). Send the "version" you read to detect concurrent changes.
    /// </summary>
    /// <param name="id">The proposal.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional JSON body: "version", "executed_on", "payables_account_id" and "vat_account_id".</param>
    /// <returns>The proposal as it is now.</returns>
    [HttpPost("settlement-proposals/{id:guid}/execute", Name = "rebates.settlement-proposals.execute")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Execute(Guid id, [FromServices] IValidator<ExecuteRebateSettlementCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var proposal = await mediator.Send(RebatesPayload.ExecuteSettlement(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.proposal_executed", "Settlement proposal executed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proposal, message));
    }

    /// <summary>Cancels a proposal that is not settled; its accruals become open again. Send the "version" you read to detect concurrent changes.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional JSON body: "version".</param>
    /// <returns>The proposal as it is now.</returns>
    [HttpPost("settlement-proposals/{id:guid}/cancel", Name = "rebates.settlement-proposals.cancel")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromServices] IValidator<CancelRebateSettlementCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var proposal = await mediator.Send(RebatesPayload.CancelSettlement(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.proposal_cancelled", "Settlement proposal cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proposal, message));
    }
}
