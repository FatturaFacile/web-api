// <copyright file="PaymentLinksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The online payment links of the invoices (module "payment_links").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payment-links")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PaymentLinksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "payment_links";

    /// <summary>The links.</summary>
    /// <param name="invoiceId">Only the links of this invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of links, or the values of a column.</returns>
    [HttpGet(Name = "payment-links.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentLinkDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery(Name = "invoice_id")] Guid? invoiceId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPaymentLinksQuery(GridRequestReader.Read(Request.Query), invoiceId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("integrations.messages.payment_links_listed", "Payment links loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>One link.</summary>
    /// <param name="id">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored link.</returns>
    [HttpGet("{id:guid}", Name = "payment-links.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PaymentLinkDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPaymentLinkQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.payment_link_loaded", "Payment link loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a hosted payment page for the open balance of an invoice.</summary>
    /// <param name="command">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link.</returns>
    [HttpPost(Name = "payment-links.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentLinkDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Store([FromBody] CreatePaymentLinkCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return StoreCoreAsync(command with { PublicBaseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}" }, cancellationToken);
    }

    /// <summary>Withdraws an open link; a payment that still arrives goes to review.</summary>
    /// <param name="id">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored link.</returns>
    [HttpPost("{id:guid}/cancel", Name = "payment-links.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentLinkDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelPaymentLinkCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.payment_link_cancelled", "Payment link cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> StoreCoreAsync(CreatePaymentLinkCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.payment_link_created", "Payment link created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
