// <copyright file="ItalianVatRegistersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Prints;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// A sectional register and its definitive print (Laravel "VatRegisterController", module "italian_vat").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/registers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatRegistersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Shows the lines of a sectional between "from" and "to" with the totals per rate and nature.
    /// </summary>
    /// <param name="sectionId">The sectional.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The register.</returns>
    [HttpGet("{sectionId:guid}", Name = "italian-vat.registers.show")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatRegisterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show(Guid sectionId, CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new GetItalianVatRegisterQuery(sectionId, reader.ReadDate("from"), reader.ReadDate("to"));
        reader.ThrowIfInvalid();
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Prints a sectional definitively, which locks the printed lines.
    /// </summary>
    /// <param name="sectionId">The sectional.</param>
    /// <param name="body">The year and the closing date.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The print.</returns>
    [HttpPost("{sectionId:guid}/prints", Name = "italian-vat.registers.print")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatRegisterPrintDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Print(Guid sectionId, [FromBody] JsonElement body, [FromServices] IValidator<PrintItalianVatRegisterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatRegisterPayloads.ReadPrintAsync(sectionId, body, validator, cancellationToken).ConfigureAwait(false);
        var print = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.register_printed", "Register printed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(print, message));
    }
}
