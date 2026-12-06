// <copyright file="ProcurementRfqsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The requests for quotation of the procurement module: drafting, publishing, comparing bids, awarding and cancelling.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/rfqs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementRfqsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the requests for quotation.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of RFQs.</returns>
    [HttpGet("", Name = "procurement.rfqs.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(ProcurementHttp.ReadRfqs(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfqs_retrieved", "Requests for quotation retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Creates a draft request for quotation. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new RFQ.</returns>
    [HttpPost("", Name = "procurement.rfqs.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RfqDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRfqCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RfqPayload.ParseCreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rfq = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_created", "Request for quotation created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.rfqs.show", new { id = rfq.Id, version = "1" }, ApiResponse.Success(rfq, message));
    }

    /// <summary>
    /// Creates a draft request for quotation from the open lines of approved requisitions. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new RFQ.</returns>
    [HttpPost("from-requisitions", Name = "procurement.rfqs.from-requisitions")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RfqDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FromRequisitions([FromBody] JsonElement body, [FromServices] IValidator<CreateRfqFromRequisitionsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RfqPayload.ParseFromRequisitionsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rfq = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_created", "Request for quotation created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.rfqs.show", new { id = rfq.Id, version = "1" }, ApiResponse.Success(rfq, message));
    }

    /// <summary>
    /// Shows one request for quotation.
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The RFQ.</returns>
    [HttpGet("{id:guid}", Name = "procurement.rfqs.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<RfqDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var rfq = await mediator.Send(new GetRfqQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_retrieved", "Request for quotation retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rfq, message));
    }

    /// <summary>
    /// Updates a draft request for quotation.
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated RFQ.</returns>
    [HttpPut("{id:guid}", Name = "procurement.rfqs.update")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RfqDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRfqCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RfqPayload.ParseUpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rfq = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_updated", "Request for quotation updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rfq, message));
    }

    /// <summary>
    /// Publishes a draft RFQ and sends the invited suppliers their portal link.
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The published RFQ.</returns>
    [HttpPost("{id:guid}/publish", Name = "procurement.rfqs.publish")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RfqDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Publish(Guid id, CancellationToken cancellationToken)
    {
        var rfq = await mediator.Send(new PublishRfqCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_published", "Request for quotation published successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rfq, message));
    }

    /// <summary>
    /// Issues a draft RFQ the legacy way (the buyer records the quotes).
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued RFQ.</returns>
    [HttpPost("{id:guid}/issue", Name = "procurement.rfqs.issue")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RfqDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Issue(Guid id, CancellationToken cancellationToken)
    {
        var rfq = await mediator.Send(new IssueRfqCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_issued", "Request for quotation issued successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rfq, message));
    }

    /// <summary>
    /// Moves the submission deadline of an RFQ later.
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The RFQ.</returns>
    [HttpPost("{id:guid}/extend-deadline", Name = "procurement.rfqs.extend-deadline")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RfqDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExtendDeadline(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ExtendRfqDeadlineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RfqActionPayload.ParseExtendAsync(id, body.GetValueOrDefault(), validator, cancellationToken).ConfigureAwait(false);
        var rfq = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_deadline_extended", "Submission deadline extended successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rfq, message));
    }

    /// <summary>
    /// Reads the side-by-side bid comparison matrix.
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrix.</returns>
    [HttpGet("{id:guid}/comparison-matrix", Name = "procurement.rfqs.comparison-matrix")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ComparisonMatrix(Guid id, CancellationToken cancellationToken)
    {
        var matrix = await mediator.Send(new GetBidComparisonMatrixQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_matrix_retrieved", "Bid comparison matrix retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(matrix, message));
    }

    /// <summary>
    /// Compares the supplier quotes of an RFQ (the legacy comparison).
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The comparison.</returns>
    [HttpGet("{id:guid}/comparison", Name = "procurement.rfqs.comparison")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Comparison(Guid id, CancellationToken cancellationToken)
    {
        var comparison = await mediator.Send(new GetLegacyComparisonQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_comparison_retrieved", "Quote comparison retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(comparison, message));
    }

    /// <summary>
    /// Records the quote a supplier sent back (the legacy flow).
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded quote.</returns>
    [HttpPost("{id:guid}/quotes", Name = "procurement.rfqs.quotes.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RfqLegacyQuoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreQuote(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordLegacyQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RfqActionPayload.ParseQuoteAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var quote = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_quote_recorded", "Supplier quote recorded successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Awards an RFQ and generates the draft purchase orders. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The awarded RFQ with its purchase orders (or the purchase order alone for the legacy request shape).</returns>
    [HttpPost("{id:guid}/award", Name = "procurement.rfqs.award")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AwardRfqResult>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Award(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<AwardRfqCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RfqActionPayload.ParseAwardAsync(id, body.GetValueOrDefault(), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_awarded", "Request for quotation awarded successfully", cancellationToken).ConfigureAwait(false);
        return command.IsLegacyShape
            ? StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result.PurchaseOrders[0], message))
            : StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Cancels a request for quotation.
    /// </summary>
    /// <param name="id">The RFQ identifier.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled RFQ.</returns>
    [HttpPost("{id:guid}/cancel", Name = "procurement.rfqs.cancel")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RfqDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<CancelRfqCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RfqActionPayload.ParseCancelAsync(id, body.GetValueOrDefault(), validator, cancellationToken).ConfigureAwait(false);
        var rfq = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_cancelled", "Request for quotation cancelled successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rfq, message));
    }
}
