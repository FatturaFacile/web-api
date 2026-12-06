// <copyright file="BlanketAgreementsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Sales;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Blanket agreements, the call-off contracts of the invoicing module (Laravel "BlanketAgreementController"): CRUD of the
/// drafts, the life cycle (activate, suspend, close, renew) and the call-off orders released against an active agreement.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/blanket-agreements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BlanketAgreementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the blanket agreements ("contact_id", "status" and "expiring_within_days" filters, grid protocol), the ones
    /// starting latest first.
    /// </summary>
    /// <param name="contactId">Restricts the agreements to a customer.</param>
    /// <param name="status">The exact status filter.</param>
    /// <param name="expiringWithinDays">Keeps the active agreements ending within that many days.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "blanket-agreements.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BlanketAgreementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "contact_id")] string? contactId,
        [FromQuery] string? status,
        [FromQuery(Name = "expiring_within_days")] string? expiringWithinDays,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBlanketAgreementsQuery(GridRequestReader.Read(Request.Query), QueryGuids.Read(contactId), status, expiringWithinDays), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("blanket_agreements.messages.listed", "Blanket agreements retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a draft blanket agreement with its lines. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The agreement fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created agreement.</returns>
    [HttpPost("", Name = "blanket-agreements.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BlanketAgreementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveBlanketAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var payload = BlanketAgreementPayload.Parse(body);
        var agreement = await mediator.Send(await payload.EnsureTypesAsync(id: null, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("blanket_agreements.messages.created", "Blanket agreement created", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("blanket-agreements.show", new { id = agreement.Id, version = "1" }, ApiResponse.Success(agreement, message));
    }

    /// <summary>
    /// Gets a blanket agreement with its customer name, its lines and its consumption.
    /// </summary>
    /// <param name="id">The agreement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement.</returns>
    [HttpGet("{id:guid}", Name = "blanket-agreements.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<BlanketAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var agreement = await mediator.Send(new GetBlanketAgreementQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("blanket_agreements.messages.retrieved", "Blanket agreement retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agreement, message));
    }

    /// <summary>
    /// Updates a draft blanket agreement; one in force changes through its life cycle only (422). Sending the lines replaces them.
    /// </summary>
    /// <param name="id">The agreement identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated agreement.</returns>
    [HttpPut("{id:guid}", Name = "blanket-agreements.update")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BlanketAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveBlanketAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var payload = BlanketAgreementPayload.Parse(body);
        var agreement = await mediator.Send(await payload.EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("blanket_agreements.messages.updated", "Blanket agreement updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agreement, message));
    }

    /// <summary>
    /// Activates a draft blanket agreement, or resumes a suspended one.
    /// </summary>
    /// <param name="id">The agreement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activated agreement.</returns>
    [HttpPost("{id:guid}/activate", Name = "blanket-agreements.activate")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BlanketAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken) =>
        ChangeStatusAsync(id, BlanketAgreementStatuses.Active, "blanket_agreements.messages.activated", "Blanket agreement activated", cancellationToken);

    /// <summary>
    /// Suspends an active blanket agreement: no call-off is accepted until it is activated again.
    /// </summary>
    /// <param name="id">The agreement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suspended agreement.</returns>
    [HttpPost("{id:guid}/suspend", Name = "blanket-agreements.suspend")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BlanketAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Suspend(Guid id, CancellationToken cancellationToken) =>
        ChangeStatusAsync(id, BlanketAgreementStatuses.Suspended, "blanket_agreements.messages.suspended", "Blanket agreement suspended", cancellationToken);

    /// <summary>
    /// Closes a blanket agreement for good.
    /// </summary>
    /// <param name="id">The agreement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed agreement.</returns>
    [HttpPost("{id:guid}/close", Name = "blanket-agreements.close")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BlanketAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Close(Guid id, CancellationToken cancellationToken) =>
        ChangeStatusAsync(id, BlanketAgreementStatuses.Closed, "blanket_agreements.messages.closed", "Blanket agreement closed", cancellationToken);

    /// <summary>
    /// Creates a draft renewal with the same lines and prices and a fresh balance. The body is optional: "valid_from" and
    /// "valid_to" replace the period that follows the old one.
    /// </summary>
    /// <param name="id">The agreement identifier.</param>
    /// <param name="body">The optional dates of the renewal.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The renewal.</returns>
    [HttpPost("{id:guid}/renew", Name = "blanket-agreements.renew")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BlanketAgreementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Renew(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RenewBlanketAgreementCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = RenewBlanketAgreementPayload.Parse(JsonBody.OrEmpty(body)).EnsureTypes(id, validator);
        var renewal = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("blanket_agreements.messages.renewed", "Blanket agreement renewed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(renewal, message));
    }

    /// <summary>
    /// Releases a call-off sales order against an active agreement inside its validity period: it takes the contract price,
    /// discount, payment terms and currency, and consumes the balance (422 when the agreement is not active, outside its
    /// validity or the balance is exceeded).
    /// </summary>
    /// <param name="id">The agreement identifier.</param>
    /// <param name="body">The lines to release and the order data.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The call-off order.</returns>
    [HttpPost("{id:guid}/call-off", Name = "blanket-agreements.call-off")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CallOff(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CallOffBlanketAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var payload = CallOffPayload.Parse(body);
        var order = await mediator.Send(await payload.EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("blanket_agreements.messages.called_off", "Call-off order created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(order, message));
    }

    private async Task<IActionResult> ChangeStatusAsync(Guid id, string target, string messageKey, string fallback, CancellationToken cancellationToken)
    {
        var agreement = await mediator.Send(new ChangeBlanketAgreementStatusCommand(id, target), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(messageKey, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agreement, message));
    }
}
