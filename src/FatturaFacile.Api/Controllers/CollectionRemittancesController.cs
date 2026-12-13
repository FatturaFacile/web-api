// <copyright file="CollectionRemittancesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CollectionRemittances.Dictionary;
using FatturaFacile.Application.CollectionRemittances.Eligible;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The value lists and the open receivables of the collection remittances, module "collection_remittances".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/collection-remittances")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollectionRemittancesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = "collection_remittances";

    /// <summary>Gets the value lists of the module and the types of the country of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dictionary.</returns>
    [HttpGet("dictionary", Name = "collections.dictionary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CollectionDictionaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dictionary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCollectionDictionaryQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Lists the open receivables a remittance can take. Query filters: batch_type, bank_account_id, due_from, due_to (yyyy-MM-dd),
    /// payment_method, customer_id and currency.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receivables with their validation.</returns>
    [HttpGet("eligible-installments", Name = "collections.eligible")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EligibleRemittanceInstallmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EligibleInstallments(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var request = new ListEligibleRemittanceInstallmentsQuery
        {
            BatchType = query["batch_type"],
            BankAccountId = query["bank_account_id"],
            DueFrom = query["due_from"],
            DueTo = query["due_to"],
            PaymentMethod = query["payment_method"],
            CustomerId = query["customer_id"],
            Currency = query["currency"],
        };
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
