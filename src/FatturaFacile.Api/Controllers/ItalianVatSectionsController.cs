// <copyright file="ItalianVatSectionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The sectionals of the Italian VAT registers (Laravel "VatSectionController", module "italian_vat"). Send an
/// "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/sections")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatSectionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the sectionals, optionally of one "register_type"; the standard ones are created on first use.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sectionals.</returns>
    [HttpGet("", Name = "italian-vat.sections.index")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatSectionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var sections = await mediator.Send(new ListItalianVatSectionsQuery(reader.ReadString("register_type")), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sections));
    }

    /// <summary>
    /// Creates a sectional.
    /// </summary>
    /// <param name="body">The new sectional.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sectional.</returns>
    [HttpPost("", Name = "italian-vat.sections.store")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatSectionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateItalianVatSectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatSectionPayloads.ReadCreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var section = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.section_created", "Section created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(section, message));
    }

    /// <summary>
    /// Renames or deactivates a sectional.
    /// </summary>
    /// <param name="id">The sectional identifier.</param>
    /// <param name="body">The changes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sectional.</returns>
    [HttpPut("{id:guid}", Name = "italian-vat.sections.update")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatSectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateItalianVatSectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatSectionPayloads.ReadUpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var section = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.section_updated", "Section updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(section, message));
    }
}
