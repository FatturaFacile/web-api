// <copyright file="LedgerUs1099RecipientsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The 1099 recipients of the general ledger (Laravel "Us1099Controller", module "ledger"). Every call needs the owner, admin or
/// accountant role of the tenant (403 otherwise); reads need the read level of the module, changes the write level. Send an
/// "Idempotency-Key" header to make retries of the writes safe. The taxpayer identification number is accepted but never returned,
/// only its last four digits.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/us-1099/recipients")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerUs1099RecipientsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the recipients by name.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipients.</returns>
    [HttpGet(Name = "general-ledger.us-1099.recipients.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<Us1099RecipientDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListUs1099RecipientsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Creates a recipient.
    /// </summary>
    /// <param name="body">The recipient fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipient.</returns>
    [HttpPost(Name = "general-ledger.us-1099.recipients.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<Us1099RecipientDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveUs1099RecipientCommand> validator, CancellationToken cancellationToken)
    {
        var command = await Us1099RecipientPayload.Parse(body).ToCommandAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var recipient = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_1099_recipient_created", "1099 recipient created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(recipient, message));
    }

    /// <summary>
    /// Updates the supplied fields of a recipient; its contact link never changes.
    /// </summary>
    /// <param name="id">The recipient identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipient.</returns>
    [HttpPut("{id:guid}", Name = "general-ledger.us-1099.recipients.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<Us1099RecipientDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveUs1099RecipientCommand> validator, CancellationToken cancellationToken)
    {
        var command = await Us1099RecipientPayload.Parse(body).ToCommandAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var recipient = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_1099_recipient_updated", "1099 recipient updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(recipient, message));
    }

    /// <summary>
    /// Deletes a recipient with its payments.
    /// </summary>
    /// <param name="id">The recipient identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "general-ledger.us-1099.recipients.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteUs1099RecipientCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_1099_recipient_deleted", "1099 recipient deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
