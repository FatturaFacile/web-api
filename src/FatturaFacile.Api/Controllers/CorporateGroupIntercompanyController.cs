// <copyright file="CorporateGroupIntercompanyController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CorporateGroup;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Operations between the companies of a corporate group.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CorporateGroupRoutes.Root + "/intercompany/transactions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CorporateGroupIntercompanyController(ISender mediator) : ControllerBase
{
    /// <summary>Lists the operations of the companies the user reaches.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "corporate-group.intercompany.index")]
    [ModuleAccess(CorporateGroupRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntercompanyTransactionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListIntercompanyTransactionsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>Books an operation on both companies. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The operation with its documents.</returns>
    [HttpPost(Name = "corporate-group.intercompany.store")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyTransactionDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RecordIntercompanyTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CorporateGroupOperationsPayload.TransactionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var transaction = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(transaction));
    }

    /// <summary>An operation with the documents of the companies the user reaches.</summary>
    /// <param name="id">The operation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The operation, as answered.</returns>
    [HttpGet("{id:guid}", Name = "corporate-group.intercompany.show")]
    [ModuleAccess(CorporateGroupRoutes.Module)]
    [ProducesResponseType<ApiResponse<IntercompanyTransactionDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var transaction = await mediator.Send(new GetIntercompanyTransactionQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(transaction));
    }

    /// <summary>Reverses both journal entries and voids the documents. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The operation.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled operation.</returns>
    [HttpPost("{id:guid}/cancel", Name = "corporate-group.intercompany.cancel")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyTransactionDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<CancelIntercompanyTransactionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CorporateGroupOperationsPayload.CancellationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var transaction = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(transaction));
    }
}
