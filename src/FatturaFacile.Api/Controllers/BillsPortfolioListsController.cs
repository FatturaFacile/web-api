// <copyright file="BillsPortfolioListsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BillsPortfolio;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.BillsPortfolio.Lists;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The bank presentation lists of the bills portfolio and the cheque deposits (Laravel "DiscountListController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bills-portfolio")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BillsPortfolioListsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BillsPortfolioController.Module;

    /// <summary>Lists the presentation lists. Query filters: list_type, status, bank_account_id.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of lists, or the distinct values of a column.</returns>
    [HttpGet("lists", Name = "portfolio.lists.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DiscountListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var filters = new DiscountListFilters(query["list_type"], query["status"], query["bank_account_id"]);
        var result = await mediator.Send(new ListDiscountListsQuery(GridRequestReader.Read(query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await TranslateAsync("listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Simulates a list: bank days, interest, commissions, net proceeds and the castelletto.</summary>
    /// <param name="body">The list.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpPost("lists/quote", Name = "portfolio.lists.quote")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ListQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Quote([FromBody] JsonElement body, [FromServices] IValidator<QuoteDiscountListQuery> validator, CancellationToken cancellationToken)
    {
        var query = await BillsPortfolioListPayload.QuoteAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var quote = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, await TranslateAsync("quoted", "Simulation calculated: nothing was changed.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates a draft list and reserves its effects. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The list.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the list.</returns>
    [HttpPost("lists", Name = "portfolio.lists.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DiscountListDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateDiscountListCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioListPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var list = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await TranslateAsync("list_created", "The list was created as a draft.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(list, message));
    }

    /// <summary>Deposits cheques in a company bank account. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The deposit.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the presented deposit list.</returns>
    [HttpPost("check-deposits", Name = "portfolio.check-deposits")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DiscountListDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Deposit([FromBody] JsonElement body, [FromServices] IValidator<DepositChecksCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioListPayload.DepositAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var list = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await TranslateAsync("checks_deposited", "The cheques were deposited.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(list, message));
    }

    /// <summary>Shows a list with its effects and terms.</summary>
    /// <param name="id">The identifier of the list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    [HttpGet("lists/{id:guid}", Name = "portfolio.lists.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DiscountListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var list = await mediator.Send(new GetDiscountListQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, await TranslateAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a draft list and frees its effects.</summary>
    /// <param name="id">The identifier of the list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpDelete("lists/{id:guid}", Name = "portfolio.lists.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDiscountListCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, await TranslateAsync("list_deleted", "The draft list was deleted.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Presents the list to the bank. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The identifier of the list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented list.</returns>
    [HttpPost("lists/{id:guid}/present", Name = "portfolio.lists.present")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DiscountListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Present(Guid id, CancellationToken cancellationToken)
    {
        var list = await mediator.Send(new PresentDiscountListCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, await TranslateAsync("list_presented", "The list was presented to the bank.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Records the bank credit of a discount or SBF list. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The identifier of the list.</param>
    /// <param name="body">The date.</param>
    /// <param name="validators">The validators.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    [HttpPost("lists/{id:guid}/credit", Name = "portfolio.lists.credit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DiscountListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Credit(Guid id, [FromBody] JsonElement body, [FromServices] IEnumerable<IValidator<CreditDiscountListCommand>> validators, CancellationToken cancellationToken)
    {
        var command = BillsPortfolioListPayload.Credit(id, body, validators);
        var list = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, await TranslateAsync("list_credited", "The bank credit was recorded.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Collects the effects that fall due. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The identifier of the list.</param>
    /// <param name="body">The date and the chosen effects.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    [HttpPost("lists/{id:guid}/settle", Name = "portfolio.lists.settle")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DiscountListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Settle(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SettleDiscountListCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioListPayload.SettleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var list = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, await TranslateAsync("list_settled", "The effects that fell due were collected.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The printable presentation list for the bank.</summary>
    /// <param name="id">The identifier of the list.</param>
    /// <param name="language">it (default), de, fr or en.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("lists/{id:guid}/pdf", Name = "portfolio.lists.pdf")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pdf(Guid id, [FromQuery(Name = "language")] string? language, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new ExportDiscountListQuery(id, Pdf: true, language), cancellationToken).ConfigureAwait(false));

    /// <summary>The list as CSV for the home banking upload.</summary>
    /// <param name="id">The identifier of the list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV.</returns>
    [HttpGet("lists/{id:guid}/export", Name = "portfolio.lists.export")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new ExportDiscountListQuery(id, Pdf: false, Language: null), cancellationToken).ConfigureAwait(false));

    private FileContentResult Download(ScanFile file) => File(file.Content.ToArray(), file.ContentType, file.FileName);

    private Task<string> TranslateAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("bills_portfolio.messages." + key, fallback, cancellationToken);
}
