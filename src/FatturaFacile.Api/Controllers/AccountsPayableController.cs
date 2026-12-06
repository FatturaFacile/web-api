// <copyright file="AccountsPayableController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Payables;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Payables;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The supplier ledger of the accounts payable module: the payables aging with its exports and the open items with their
/// disputes, administrative blocks and cash discount terms (module "accounts_payable").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/accounts-payable")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AccountsPayableController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The accounts payable module.</summary>
    public const string PayablesModule = AccountingPayablesController.PayablesModule;

    /// <summary>
    /// The aging report of the open supplier invoices, with the detail lines of each supplier unless "detail" is off.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The aging buckets, the totals and the suppliers.</returns>
    [HttpGet("aging", Name = "accounts-payable.aging")]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<LedgerAgingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Aging(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new GetLedgerAgingQuery(PayablesAgingFilterPayload.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.aging_retrieved", "Aging report retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>
    /// Downloads the aging report as a PDF.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("aging/export/pdf", Name = "accounts-payable.aging.pdf")]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> ExportAgingPdf(CancellationToken cancellationToken) => ExportAgingAsync(spreadsheet: false, cancellationToken);

    /// <summary>
    /// Downloads the aging report as a spreadsheet.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("aging/export/xlsx", Name = "accounts-payable.aging.xlsx")]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> ExportAgingXlsx(CancellationToken cancellationToken) => ExportAgingAsync(spreadsheet: true, cancellationToken);

    /// <summary>
    /// Lists the supplier open items with their cash discount figures.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of open items.</returns>
    [HttpGet("open-items", Name = "accounts-payable.open-items.index")]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OpenItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> OpenItems(CancellationToken cancellationToken)
    {
        var query = new ListOpenItemsQuery(GridRequestReader.Read(Request.Query), OpenItemsFilterPayload.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("payables.messages.open_items_retrieved", "Supplier open items retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Registers a manual supplier open item.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created open item.</returns>
    [HttpPost("open-items", Name = "accounts-payable.open-items.store")]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OpenItemDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateOpenItem([FromBody] JsonElement body, [FromServices] IValidator<CreateOpenItemCommand> validator, CancellationToken cancellationToken)
    {
        var payload = OpenItemPayload.Parse(body);
        var item = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.open_item_created", "Supplier open item registered.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Shows a supplier open item.
    /// </summary>
    /// <param name="id">The item to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open item.</returns>
    [HttpGet("open-items/{id:guid}", Name = "accounts-payable.open-items.show")]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<OpenItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ShowOpenItem(Guid id, CancellationToken cancellationToken)
    {
        var item = await mediator.Send(new GetOpenItemQuery(id, PayablesQuery.Value(Request.Query, "as_of")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.open_item_retrieved", "Supplier open item retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Puts an open item under administrative block.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The blocked item.</returns>
    [HttpPost("open-items/{id:guid}/block", Name = "accounts-payable.open-items.block")]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OpenItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BlockOpenItem(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<HoldOpenItemCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PayableReasonPayload.Parse(body);
        var item = await mediator.Send(await payload.EnsureHoldAsync(id, dispute: false, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.open_item_blocked", "The open item is now under administrative block.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Puts an open item in dispute.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The disputed item.</returns>
    [HttpPost("open-items/{id:guid}/dispute", Name = "accounts-payable.open-items.dispute")]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OpenItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DisputeOpenItem(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<HoldOpenItemCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PayableReasonPayload.Parse(body);
        var item = await mediator.Send(await payload.EnsureHoldAsync(id, dispute: true, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.open_item_disputed", "The open item is now in dispute.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Lists the audit history of an open item, oldest first.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The history entries.</returns>
    [HttpGet("open-items/{id:guid}/history", Name = "accounts-payable.open-items.history")]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OpenItemEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> OpenItemHistory(Guid id, CancellationToken cancellationToken)
    {
        var history = await mediator.Send(new GetOpenItemHistoryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.history_retrieved", "History of the open item retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(history, message));
    }

    /// <summary>
    /// Lifts the dispute or the administrative block of an open item.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The released item.</returns>
    [HttpPost("open-items/{id:guid}/release", Name = "accounts-payable.open-items.release")]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OpenItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReleaseOpenItem(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReleaseOpenItemCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PayableReasonPayload.Parse(body);
        var item = await mediator.Send(await payload.EnsureReleaseOpenItemAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.open_item_released", "The open item was released.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Sets or clears the cash discount terms of one document, overriding the supplier terms.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    [HttpPut("open-items/{id:guid}/skonto-terms", Name = "accounts-payable.open-items.skonto-terms")]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OpenItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SetSkontoTerms(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SetOpenItemSkontoTermsCommand> validator, CancellationToken cancellationToken)
    {
        var payload = OpenItemSkontoTermsPayload.Parse(body);
        var item = await mediator.Send(await payload.EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.skonto_terms_saved", "Cash-discount terms of the document saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    private async Task<IActionResult> ExportAgingAsync(bool spreadsheet, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportPayablesAgingQuery(PayablesAgingFilterPayload.Read(Request.Query), spreadsheet), cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }
}
