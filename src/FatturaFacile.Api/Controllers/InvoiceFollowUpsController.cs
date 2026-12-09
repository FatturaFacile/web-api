// <copyright file="InvoiceFollowUpsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.CrossBorder;
using FatturaFacile.Application.Sales.Reminders;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The cross-border checks and the payment reminders of a sales invoice (Laravel "InvoiceCustomsOriginController",
/// "ForeignTradeController::readiness" and "PaymentReminderController", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/invoices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoiceFollowUpsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    private const string CustomsMessageKey = "api.customs_origin_evaluated";
    private const string CustomsMessage = "Customs origin evaluated successfully";

    /// <summary>
    /// Evaluates the preferential origin of an invoice; with "apply" the outcome is stored on it.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="body">The optional "locale", "customs_auth_number" and "apply".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the evaluation; 403 when applying to a locked invoice.</returns>
    [HttpPost("{id:guid}/evaluate-customs-origin", Name = "sales.invoices.evaluate-customs-origin")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsOriginDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EvaluateCustomsOrigin(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<EvaluateCustomsOriginCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CustomsOriginPayload.ReadAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(CustomsMessageKey, CustomsMessage, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Tells what the invoice lacks for customs and Intrastat.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the outcome.</returns>
    [HttpGet("{id:guid}/cross-border-readiness", Name = "sales.invoices.cross-border-readiness")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CrossBorderReadinessDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CrossBorderReadiness(Guid id, CancellationToken cancellationToken)
    {
        var readiness = await mediator.Send(new GetCrossBorderReadinessQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(CustomsMessageKey, CustomsMessage, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(readiness, message));
    }

    /// <summary>
    /// Lists the reminders of an invoice by level.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the reminders.</returns>
    [HttpGet("{id:guid}/reminders", Name = "sales.invoices.reminders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentReminderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reminders(Guid id, CancellationToken cancellationToken)
    {
        var reminders = await mediator.Send(new ListPaymentRemindersQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.reminders_list", "Reminders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(reminders, message));
    }

    /// <summary>
    /// Queues the next reminder of an unpaid invoice whose customer has an e-mail address (422 otherwise). Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the reminder.</returns>
    [HttpPost("{id:guid}/reminders", Name = "sales.invoices.reminders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentReminderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SendReminder(Guid id, CancellationToken cancellationToken)
    {
        var reminder = await mediator.Send(new SendPaymentReminderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.reminder_queued", "Reminder queued successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(reminder, message));
    }
}
