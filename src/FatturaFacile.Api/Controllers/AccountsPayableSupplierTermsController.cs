// <copyright file="AccountsPayableSupplierTermsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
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
/// The cash-discount (Skonto) agreements with the suppliers (module "accounts_payable").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/accounts-payable/supplier-terms")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AccountsPayableSupplierTermsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the cash-discount agreements, optionally of one supplier.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreements.</returns>
    [HttpGet("", Name = "accounts-payable.supplier-terms.index")]
    [ModuleAccess(AccountsPayableController.PayablesModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SupplierTermDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var terms = await mediator.Send(new ListSupplierTermsQuery(PayablesQuery.Value(Request.Query, "supplier_id")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.supplier_terms_retrieved", "Cash-discount agreements retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(terms, message));
    }

    /// <summary>
    /// Registers a cash-discount agreement, given as a percentage and days or as the text of the payment clause.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement.</returns>
    [HttpPost("", Name = "accounts-payable.supplier-terms.store")]
    [ModuleAccess(AccountsPayableController.PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierTermDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSupplierTermCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SupplierTermPayload.Parse(body);
        var term = await mediator.Send(await payload.EnsureCreateAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.supplier_term_saved", "Cash-discount agreement saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(term, message));
    }

    /// <summary>
    /// Reads the cash-discount terms of a payment clause without saving anything.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The terms found.</returns>
    [HttpPost("parse", Name = "accounts-payable.supplier-terms.parse")]
    [ModuleAccess(AccountsPayableController.PayablesModule)]
    [ProducesResponseType<ApiResponse<SupplierTermClauseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Parse([FromBody] JsonElement body, [FromServices] IValidator<ParseSupplierTermClauseQuery> validator, CancellationToken cancellationToken)
    {
        var payload = SupplierTermPayload.Parse(body);
        var terms = await mediator.Send(await payload.EnsureParseAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.clause_parsed", "Payment clause read.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(terms, message));
    }

    /// <summary>
    /// Changes a cash-discount agreement.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed agreement.</returns>
    [HttpPut("{id:guid}", Name = "accounts-payable.supplier-terms.update")]
    [ModuleAccess(AccountsPayableController.PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierTermDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSupplierTermCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SupplierTermPayload.Parse(body);
        var term = await mediator.Send(await payload.EnsureUpdateAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.supplier_term_saved", "Cash-discount agreement saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(term, message));
    }

    /// <summary>
    /// Removes a cash-discount agreement.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "accounts-payable.supplier-terms.destroy")]
    [ModuleAccess(AccountsPayableController.PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSupplierTermCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.supplier_term_deleted", "Cash-discount agreement removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
