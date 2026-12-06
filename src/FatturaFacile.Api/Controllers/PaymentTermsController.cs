// <copyright file="PaymentTermsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Catalog;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Payment terms: the shared ones plus those of the active tenant (Laravel "PaymentTermController", module
/// "invoicing"). Shared terms are read-only for tenant users.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/catalog/payment-terms")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PaymentTermsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the payment terms.
    /// </summary>
    public const string Module = "invoicing";

    private const string Resource = "payment_term";

    /// <summary>
    /// Lists the payment terms by name, with their installments.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment terms.</returns>
    [HttpGet(Name = "catalog.payment-terms.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentTermDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var terms = await mediator.Send(new ListPaymentTermsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(terms, message));
    }

    /// <summary>
    /// Gets a payment term with its installments.
    /// </summary>
    /// <param name="id">The payment term identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment term.</returns>
    [HttpGet("{id:guid}", Name = "catalog.payment-terms.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PaymentTermDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var term = await mediator.Send(new GetPaymentTermQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(term, message));
    }

    /// <summary>
    /// Computes the due dates of an amount under a payment term ("amount" required, "date" defaults to today).
    /// </summary>
    /// <param name="id">The payment term identifier.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schedule.</returns>
    [HttpGet("{id:guid}/schedule", Name = "catalog.payment-terms.schedule")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PaymentScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Schedule(Guid id, [FromServices] IValidator<GetPaymentScheduleQuery> validator, CancellationToken cancellationToken)
    {
        var fields = Request.Query.ToJsonObject();
        var reader = new JsonFieldReader();
        var query = new GetPaymentScheduleQuery(id)
        {
            Amount = reader.ReadDecimal(fields, "amount"),
            Date = reader.ReadDate(fields, "date"),
        };
        var schedule = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("catalog.messages.schedule_computed", "Payment schedule computed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(schedule, message));
    }

    /// <summary>
    /// Creates a payment term. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The payment term fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created payment term.</returns>
    [HttpPost(Name = "catalog.payment-terms.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentTermDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SavePaymentTermCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PaymentTermPayload.Parse(body);
        var term = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("catalog.payment-terms.show", new { id = term.Id, version = "1" }, ApiResponse.Success(term, message));
    }

    /// <summary>
    /// Updates the supplied fields of a payment term; supplied installments replace the stored ones.
    /// </summary>
    /// <param name="id">The payment term identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated payment term.</returns>
    [HttpPut("{id:guid}", Name = "catalog.payment-terms.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentTermDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePaymentTermCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PaymentTermPayload.Parse(body);
        var term = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(term, message));
    }

    /// <summary>
    /// Deletes a payment term and its installments.
    /// </summary>
    /// <param name="id">The payment term identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "catalog.payment-terms.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePaymentTermCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
