// <copyright file="ReturnsCustomerReturnsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Returns;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Returns.CreditNotes;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Returns.Summary;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The customer returns and their credit notes, module "returns" (Laravel "CustomerReturnController" and "SummaryController"):
/// eligibility, request, approval, receipt, label, fiscal check and credit note, and the returns dashboard. Send an
/// "Idempotency-Key" header on the changes to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ReturnsModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnsCustomerReturnsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the returns dashboard of a period.</summary>
    /// <param name="from">The first day, "yyyy-MM-dd" (default a year ago).</param>
    /// <param name="to">The last day, "yyyy-MM-dd" (default today).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("summary", Name = "returns.summary")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<ReturnsSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary([FromQuery(Name = "from")] string? from, [FromQuery(Name = "to")] string? to, CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(new GetReturnsSummaryQuery(from, to), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Lists the customer returns as a grid page, the latest request first.</summary>
    /// <param name="filters">The optional filters: status, channel and search.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of customer returns, or the distinct values of a column.</returns>
    [HttpGet("customer-returns", Name = "returns.customer-returns.index")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomerReturnDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] CustomerReturnFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Requests the return of goods sold to a customer; a return after its window needs an approver who overrides it.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer return with its lines.</returns>
    [HttpPost("customer-returns", Name = "returns.customer-returns.store")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomerReturnDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCustomerReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomerReturnPayload.NewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.customer_return_saved", "The customer return was saved.", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("returns.customer-returns.show", new { id = created.Id, version = "1" }, ApiResponse.Success(created, message));
    }

    /// <summary>Gets a customer return with its lines.</summary>
    /// <param name="id">The customer return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer return with its lines.</returns>
    [HttpGet("customer-returns/{id:guid}", Name = "returns.customer-returns.show")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<CustomerReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var customerReturn = await mediator.Send(new GetCustomerReturnQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(customerReturn, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Authorises a requested customer return; only an approver of the returns can.</summary>
    /// <param name="id">The customer return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer return with its lines.</returns>
    [HttpPost("customer-returns/{id:guid}/approve", Name = "returns.customer-returns.approve")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomerReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ApproveCustomerReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomerReturnPayload.ApproveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var customerReturn = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.customer_return_approved", "The customer return was approved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(customerReturn, message));
    }

    /// <summary>Records the goods of a customer return arriving in the warehouse.</summary>
    /// <param name="id">The customer return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer return with its lines.</returns>
    [HttpPost("customer-returns/{id:guid}/receive", Name = "returns.customer-returns.receive")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomerReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReceiveCustomerReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomerReturnPayload.ReceiveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var customerReturn = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.customer_return_received", "The goods of the customer return were received.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(customerReturn, message));
    }

    /// <summary>Gets the barcode and the shipping label payload of a customer return.</summary>
    /// <param name="id">The customer return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The label.</returns>
    [HttpGet("customer-returns/{id:guid}/label", Name = "returns.customer-returns.label")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<ReturnLabelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Label(Guid id, CancellationToken cancellationToken)
    {
        var label = await mediator.Send(new GetReturnLabelQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(label, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Checks whether goods can be returned and what the return would cost; nothing is stored.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The eligibility.</returns>
    [HttpPost("eligibility-check", Name = "returns.eligibility-check")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<ReturnEligibilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EligibilityCheck([FromBody] JsonElement body, [FromServices] IValidator<CheckReturnEligibilityQuery> validator, CancellationToken cancellationToken)
    {
        var query = await CustomerReturnPayload.EligibilityAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var eligibility = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(eligibility, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Previews the fiscal rules (Art. 26 DPR 633/72, Art. 41 LIVA) of the credit note of a customer return.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fiscal check.</returns>
    [HttpPost("credit-note-check", Name = "returns.credit-note-check")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<CreditNoteCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreditNoteCheck([FromBody] JsonElement body, [FromServices] IValidator<CheckReturnCreditNoteQuery> validator, CancellationToken cancellationToken)
    {
        var query = await CustomerReturnPayload.CreditNoteCheckAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var check = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(check, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Issues the credit note of a customer return and settles the return; only an approver of the returns can.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credit note.</returns>
    [HttpPost("credit-notes", Name = "returns.credit-notes.store")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReturnCreditNoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> IssueCreditNote([FromBody] JsonElement body, [FromServices] IValidator<IssueReturnCreditNoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomerReturnPayload.CreditNoteAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var note = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.credit_note_issued", "The credit note was issued.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(note, message));
    }

    private async Task<IActionResult> ListAsync(CustomerReturnFilterQuery filters, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCustomerReturnsQuery(GridRequestReader.Read(Request.Query), filters.Status, filters.Channel, filters.Search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("returns.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private Task<string> LoadedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("returns.messages.loaded", "Data retrieved successfully.", cancellationToken);
}
