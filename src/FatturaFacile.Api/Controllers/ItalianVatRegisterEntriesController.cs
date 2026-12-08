// <copyright file="ItalianVatRegisterEntriesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The lines of the Italian VAT registers (Laravel "VatRegisterController", module "italian_vat"). Send an "Idempotency-Key"
/// header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/register-entries")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatRegisterEntriesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Records a document with the next protocol number of the sectional and year.
    /// </summary>
    /// <param name="body">The document.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line.</returns>
    [HttpPost("", Name = "italian-vat.entries.store")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatRegisterEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RecordItalianVatEntryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatRegisterPayloads.ReadEntryAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var entry = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.entry_registered", "Entry registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(entry, message));
    }

    /// <summary>
    /// Cancels a line with an opposite line in an open period.
    /// </summary>
    /// <param name="id">The line.</param>
    /// <param name="body">The date and the reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The opposite line.</returns>
    [HttpPost("{id:guid}/reverse", Name = "italian-vat.entries.reverse")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatRegisterEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reverse(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReverseItalianVatEntryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatRegisterPayloads.ReadReversalAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var entry = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.entry_reversed", "Entry reversed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(entry, message));
    }

    /// <summary>
    /// Deletes a line that is not printed; its protocol number is not reused.
    /// </summary>
    /// <param name="id">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "italian-vat.entries.destroy")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteItalianVatEntryCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
