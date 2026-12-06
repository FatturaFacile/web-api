// <copyright file="BillingPlansController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Billing plans (milestone billing) of the sales orders (Laravel "BillingPlanController", module "invoicing"). Send an
/// "Idempotency-Key" header to make a retry of a creating call safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/billing-plans")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BillingPlansController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the billing plans with their items, newest first, optionally of one sales order or in one status.
    /// </summary>
    /// <param name="salesOrderId">Restricts the list to the plans of one order.</param>
    /// <param name="status">Restricts the list to one status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The billing plans.</returns>
    [HttpGet("", Name = "invoicing.billing-plans.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BillingPlanDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "sales_order_id")] string? salesOrderId, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBillingPlansQuery(GridRequestReader.Read(Request.Query), QueryGuids.Read(salesOrderId), status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("invoicing.messages.billing_plans_listed", "Billing plans retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a billing plan on a sales order.
    /// </summary>
    /// <param name="body">The order and the items.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created plan.</returns>
    [HttpPost("", Name = "invoicing.billing-plans.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BillingPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateBillingPlanCommand> validator, CancellationToken cancellationToken)
    {
        var payload = CreateBillingPlanPayload.Parse(body);
        var plan = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.billing_plan_created", "Billing plan created", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("invoicing.billing-plans.show", new { id = plan.Id, version = "1" }, ApiResponse.Success(plan, message));
    }

    /// <summary>
    /// Invoices every pending item of the active plans whose target date is on or before a date; an item that is refused is
    /// reported in "errors" and does not stop the others.
    /// </summary>
    /// <param name="body">The up-to date.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoices issued and the items refused.</returns>
    [HttpPost("run", Name = "invoicing.billing-plans.run")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BillingPlanRunResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Run([FromBody] JsonElement body, [FromServices] IValidator<RunBillingPlansCommand> validator, CancellationToken cancellationToken)
    {
        var payload = RunBillingPlansPayload.Parse(body);
        var result = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.billing_plans_run", "Billing plans invoiced", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Gets a billing plan with its items.
    /// </summary>
    /// <param name="id">The billing plan identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    [HttpGet("{id:guid}", Name = "invoicing.billing-plans.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<BillingPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var plan = await mediator.Send(new GetBillingPlanQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.billing_plan_retrieved", "Billing plan retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, message));
    }

    /// <summary>
    /// Cancels an active plan: its pending items are cancelled, the invoiced ones stay.
    /// </summary>
    /// <param name="id">The billing plan identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled plan.</returns>
    [HttpPost("{id:guid}/cancel", Name = "invoicing.billing-plans.cancel")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BillingPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var plan = await mediator.Send(new CancelBillingPlanCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.billing_plan_cancelled", "Billing plan cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, message));
    }

    /// <summary>
    /// Issues the invoice of one pending item of an active plan.
    /// </summary>
    /// <param name="id">The billing plan identifier.</param>
    /// <param name="itemId">The item identifier.</param>
    /// <param name="body">The optional overrides.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    [HttpPost("{id:guid}/items/{itemId:guid}/invoice", Name = "invoicing.billing-plans.items.invoice")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> InvoiceItem(
        Guid id,
        Guid itemId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<InvoiceBillingPlanItemCommand> validator,
        CancellationToken cancellationToken)
    {
        var payload = InvoiceBillingPlanItemPayload.Parse(JsonBody.OrEmpty(body));
        var invoice = await mediator.Send(await payload.EnsureTypesAsync(id, itemId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.billing_plan_item_invoiced", "Billing plan item invoiced", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invoice, message));
    }
}
