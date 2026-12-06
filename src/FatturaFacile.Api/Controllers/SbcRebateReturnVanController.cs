// <copyright file="SbcRebateReturnVanController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SalesBoundedContext;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BoundedContext.GdoRebates;
using FatturaFacile.Application.Sales.BoundedContext.ReverseReturns;
using FatturaFacile.Application.Sales.BoundedContext.VanRoutes;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// GDO rebates, reverse returns and van routes (Laravel "RebateReturnVanController"), module "sales_bounded_context". Every list uses the grid protocol and every record belongs to the active tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales-bounded-context")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SbcRebateReturnVanController(ISender mediator, ResourceMessages messages) : SbcControllerBase(mediator, messages)
{
    /// <summary>
    /// Lists the GDO rebate agreement records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("gdo-rebates", Name = "sales-bounded-context.gdo-rebates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcGdoRebateAgreementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> RebatesIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcGdoRebateAgreementDto>("sbc_gdo_rebate", cancellationToken);

    /// <summary>
    /// Calculates a GDO rebate agreement and its monthly accrual ("POST /api/v1/sales-bounded-context/gdo-rebates"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("gdo-rebates", Name = "sales-bounded-context.gdo-rebates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcGdoRebateAgreementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RebatesStore([FromBody] JsonElement body, [FromServices] IValidator<StoreGdoRebateAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StoreGdoRebateAgreementPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_gdo_rebate", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Settles the agreement with a TD04 credit note for the provisioned accrual; an agreement already settled is returned as it is. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The identifier of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated record.</returns>
    [HttpPost("gdo-rebates/{id:guid}/settle-credit-note", Name = "sales-bounded-context.gdo-rebates.settle-credit-note")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcGdoRebateAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RebatesSettleCreditNote(Guid id, CancellationToken cancellationToken)
    {
        var command = new SettleGdoRebateCreditNoteCommand(id);
        return await UpdatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_gdo_rebate", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the reverse logistics return records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("reverse-returns", Name = "sales-bounded-context.reverse-returns.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcReverseLogisticsReturnDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ReturnsIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcReverseLogisticsReturnDto>("sbc_reverse_return", cancellationToken);

    /// <summary>
    /// Processes a reverse logistics return and issues its credit note ("POST /api/v1/sales-bounded-context/reverse-returns"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("reverse-returns", Name = "sales-bounded-context.reverse-returns.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcReverseLogisticsReturnDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReturnsStore([FromBody] JsonElement body, [FromServices] IValidator<ProcessReverseReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProcessReverseReturnPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_reverse_return", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the van selling route records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("van-routes", Name = "sales-bounded-context.van-routes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcVanSellingRouteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> VanRoutesIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcVanSellingRouteDto>("sbc_van_route", cancellationToken);

    /// <summary>
    /// Reconciles a van selling route ("POST /api/v1/sales-bounded-context/van-routes"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("van-routes", Name = "sales-bounded-context.van-routes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcVanSellingRouteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> VanRoutesStore([FromBody] JsonElement body, [FromServices] IValidator<ReconcileVanRouteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReconcileVanRoutePayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_van_route", cancellationToken).ConfigureAwait(false);
    }
}
