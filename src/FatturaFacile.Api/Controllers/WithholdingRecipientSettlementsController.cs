// <copyright file="WithholdingRecipientSettlementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.WithholdingRecipients;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The simulator and the settlement centre of the compensations (Laravel "CompensationController" and "SettlementController", module "withholding_recipients").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/withholding-recipients")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WithholdingRecipientSettlementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "withholding_recipients";

    /// <summary>Simulates the withholdings and the net payable amount of a compensation; nothing is saved, so read access is enough.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("compensations/simulate", Name = "withholding-recipients.compensations.simulate")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CompensationSimulationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Simulate([FromBody] JsonElement body, [FromServices] IValidator<SimulateCompensationQuery> validator, CancellationToken cancellationToken)
    {
        var query = await WithholdingRecipientPayload.SimulationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The tax register of the posted compensations, latest payment first (25 per page by default).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settlements", Name = "withholding-recipients.settlements.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecipientSettlementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new ListRecipientSettlementsQuery(
            GridRequestReader.Read(Request.Query),
            reader.ReadGuid("recipient_profile_id"),
            reader.ReadText("regime"),
            reader.ReadText("jurisdiction"),
            reader.ReadInt("tax_year"),
            reader.ReadText("accrual_month"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await result.ToWithholdingResponseAsync(messages, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Posts the payment of a compensation and schedules the F24. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("settlements", Name = "withholding-recipients.settlements.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecipientSettlementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<PostRecipientPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WithholdingRecipientPayload.PaymentAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("posted", "Compensation posted.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Posts several payments in one transaction. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("settlements/batch", Name = "withholding-recipients.settlements.batch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecipientSettlementDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Batch([FromBody] JsonElement body, [FromServices] IValidator<PostRecipientPaymentBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WithholdingRecipientPayload.BatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("batchPosted", "Compensations posted.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a posted compensation.</summary>
    /// <param name="id">The settlement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settlements/{id:guid}", Name = "withholding-recipients.settlements.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RecipientSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRecipientSettlementQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("withholdingRecipients.message." + key, fallback, cancellationToken);
}
