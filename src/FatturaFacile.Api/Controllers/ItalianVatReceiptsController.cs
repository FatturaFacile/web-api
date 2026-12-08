// <copyright file="ItalianVatReceiptsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Receipts;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The register of the daily receipts and the ventilation of the takings (Laravel "ReceiptsController", module "italian_vat").
/// Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/receipts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatReceiptsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Splits the gross takings by rate; nothing is saved.
    /// </summary>
    /// <param name="body">The takings and the purchase basis.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The split.</returns>
    [HttpPost("ventilation/preview", Name = "italian-vat.receipts.preview")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatVentilationResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewItalianVatVentilationQuery> validator, CancellationToken cancellationToken)
    {
        var query = await ItalianVatReceiptsPayloads.ReadPreviewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Registers the ventilated takings of a day.
    /// </summary>
    /// <param name="body">The takings and the purchase basis.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ventilation and its register lines.</returns>
    [HttpPost("ventilation", Name = "italian-vat.receipts.ventilate")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatVentilatedTakingsDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ventilate([FromBody] JsonElement body, [FromServices] IValidator<RegisterItalianVatVentilationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatReceiptsPayloads.ReadVentilationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, await RegisteredAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Registers takings already split by rate.
    /// </summary>
    /// <param name="body">The takings by rate.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The register lines.</returns>
    [HttpPost("by-rate", Name = "italian-vat.receipts.by-rate")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatRegisterEntryDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ByRate([FromBody] JsonElement body, [FromServices] IValidator<RegisterItalianVatReceiptsByRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatReceiptsPayloads.ReadByRateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var entries = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(entries, await RegisteredAsync(cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> RegisteredAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("italian_vat.messages.takings_registered", "Takings registered", cancellationToken);
}
