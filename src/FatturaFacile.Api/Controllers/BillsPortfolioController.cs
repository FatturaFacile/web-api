// <copyright file="BillsPortfolioController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BillsPortfolio;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.BillsPortfolio.Effects;
using FatturaFacile.Application.BillsPortfolio.Lookups;
using FatturaFacile.Application.BillsPortfolio.StampRules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The vault of cheques and bills of exchange and its lookups, module "bills_portfolio" (Laravel "EffectController" and
/// "LookupController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bills-portfolio")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BillsPortfolioController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = "bills_portfolio";

    /// <summary>Gets the codes of the module and the transitions of the state machine.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dictionary.</returns>
    [HttpGet("dictionary", Name = "portfolio.dictionary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PortfolioDictionaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dictionary(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetPortfolioDictionaryQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the open customer invoice installments an effect can cover.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="dueFrom">The first due date (yyyy-MM-dd).</param>
    /// <param name="dueTo">The last due date (yyyy-MM-dd).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The installments.</returns>
    [HttpGet("eligible-installments", Name = "portfolio.eligible")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EligibleInstallmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> EligibleInstallments(
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery(Name = "currency")] string? currency,
        [FromQuery(Name = "due_from")] string? dueFrom,
        [FromQuery(Name = "due_to")] string? dueTo,
        CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new ListEligibleInstallmentsQuery(customerId, currency, dueFrom, dueTo), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the open invoices of a supplier a payable bill can settle.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open items.</returns>
    [HttpGet("supplier-open-items", Name = "portfolio.supplier-items")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SupplierOpenItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> SupplierOpenItems([FromQuery(Name = "supplier_id")] string? supplierId, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new ListSupplierOpenItemsQuery(supplierId), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Computes the statutory stamp duty of a bill and checks the declared one.</summary>
    /// <param name="body">The instrument.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessment.</returns>
    [HttpPost("stamp-duty/calculate", Name = "portfolio.stamp.calculate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StampAssessment>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StampDuty([FromBody] JsonElement body, [FromServices] IValidator<CalculateStampDutyQuery> validator, CancellationToken cancellationToken)
    {
        var query = await BillsPortfolioPayload.CalculateStampDutyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the effects, earliest due first. Query filters: status (comma separated), effect_type, direction, customer_id, supplier_id,
    /// bank_account_id, stamp_status, due_from and due_to (yyyy-MM-dd) and q (number, protocol or drawee).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of effects, or the distinct values of a column.</returns>
    [HttpGet("effects", Name = "portfolio.effects.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EffectDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Effects(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var filters = new EffectFilters(query["status"], query["effect_type"], query["direction"], query["customer_id"], query["supplier_id"], query["bank_account_id"], query["stamp_status"], query["due_from"], query["due_to"], query["q"]);
        var result = await mediator.Send(new ListEffectsQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("bills_portfolio.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows an effect with its allocations, audit trail and renewals.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The effect with its trail.</returns>
    [HttpGet("effects/{id:guid}", Name = "portfolio.effects.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EffectDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Effect(Guid id, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetEffectQuery(id), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Registers a cheque, promissory note, accepted draft or payable bill, linking it to the schedule and booking it. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The effect.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the effect.</returns>
    [HttpPost("effects", Name = "portfolio.effects.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EffectDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register([FromBody] JsonElement body, [FromServices] IValidator<RegisterEffectCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.RegisterEffectAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var effect = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bills_portfolio.messages.effect_registered", "The effect was registered in the portfolio.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(effect, message));
    }

    /// <summary>Changes the details of an effect still in the vault. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="body">The details.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed effect.</returns>
    [HttpPut("effects/{id:guid}", Name = "portfolio.effects.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EffectDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateEffectCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.UpdateEffectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var effect = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bills_portfolio.messages.effect_saved", "The effect was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(effect, message));
    }

    private async Task<IActionResult> LoadedAsync<T>(T data, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("bills_portfolio.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
