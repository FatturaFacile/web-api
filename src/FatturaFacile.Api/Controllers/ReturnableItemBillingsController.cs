// <copyright file="ReturnableItemBillingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ReturnableItems;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Demurrage and buyout billings, module "rti".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rti/billings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnableItemBillingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = ReturnableItemsController.Module;

    /// <summary>The billings.</summary>
    /// <param name="status">Status filter.</param>
    /// <param name="billingType">Demurrage rental or lost asset buyout filter.</param>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Counterparty contact identifier.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("", Name = "rti.billings.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Index(
        [FromQuery] string? status,
        [FromQuery(Name = "billing_type")] string? billingType,
        [FromQuery(Name = "counterparty_type")] string? counterpartyType,
        [FromQuery(Name = "counterparty_id")] Guid? counterpartyId,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiBillingsQuery(new RtiBillingFilter(status, billingType, counterpartyType, counterpartyId), page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>One billing.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("{id:guid}", Name = "rti.billings.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiBillingQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Calculates a run.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPost("preview", Name = "rti.billings.preview")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Preview([FromBody] RtiBillingRunInput input, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new PreviewRtiBillingQuery(input), cancellationToken).ConfigureAwait(false), "billing_previewed", cancellationToken).ConfigureAwait(false);

    /// <summary>Creates the drafts of a run.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("generate", Name = "rti.billings.generate")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Generate([FromBody] RtiBillingRunInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GenerateRtiBillingsCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("RTI.MSG.billing_generated", "Operation successful", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(data, message));
    }

    /// <summary>Approves a draft.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPost("{id:guid}/approve", Name = "rti.billings.approve")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ApproveRtiBillingCommand(id), cancellationToken).ConfigureAwait(false), "billing_approved", cancellationToken).ConfigureAwait(false);

    /// <summary>Cancels an open billing.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPost("{id:guid}/cancel", Name = "rti.billings.cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new CancelRtiBillingCommand(id), cancellationToken).ConfigureAwait(false), "billing_cancelled", cancellationToken).ConfigureAwait(false);

    /// <summary>Issues the invoice.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPost("{id:guid}/invoice", Name = "rti.billings.invoice")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Invoice(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new InvoiceRtiBillingCommand(id), cancellationToken).ConfigureAwait(false), "billing_invoiced", cancellationToken).ConfigureAwait(false);

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(data, await messages.TranslateAsync("RTI.MSG." + key, "Operation successful", cancellationToken).ConfigureAwait(false)));
}
