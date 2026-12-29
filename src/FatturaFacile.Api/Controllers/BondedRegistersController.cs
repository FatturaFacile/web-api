// <copyright file="BondedRegistersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BondedWarehouses;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BondedWarehouses;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Comprehensive guarantee, IVA warehouse register and register exports.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The resource messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bonded-warehouses")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BondedRegistersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BondedWarehousesController.Module;

    /// <summary>Ceiling, utilized amount and available plafond of every authorization.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("cgu/plafond", Name = "bonded-warehouses.cgu.plafond")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PlafondDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Plafond(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetCguPlafondQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Engagements and releases of the guarantee.</summary>
    /// <param name="filter">The query string.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("cgu/ledger", Name = "bonded-warehouses.cgu.ledger")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CguLedgerDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Ledger([FromQuery] BondedRegisterFilter filter, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(BondedRegisterQueries.Ledger(filter), cancellationToken).ConfigureAwait(false)));

    /// <summary>Rows of the IVA warehouse register.</summary>
    /// <param name="filter">The query string.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("vat-register", Name = "bonded-warehouses.vat-register.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VatRegisterDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Register([FromQuery] BondedRegisterFilter filter, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(BondedRegisterQueries.Register(filter), cancellationToken).ConfigureAwait(false)));

    /// <summary>Records goods loaded into an IVA warehouse.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("vat-register/inbound", Name = "bonded-warehouses.vat-register.inbound")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatRegisterDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Inbound(
        [FromBody] JsonElement body,
        [FromServices] IValidator<RegisterVatInboundCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.VatInboundAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.vatInboundRegistered", "The load was recorded in the IVA warehouse register.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Calculates an extraction without recording it.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("vat-register/extraction/preview", Name = "bonded-warehouses.vat-register.extraction.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatExtractionPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(
        [FromBody] JsonElement body,
        [FromServices] IValidator<VatExtractionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.PreviewExtractionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.extractionPreviewed", "Extraction preview calculated: nothing was recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Preview, message));
    }

    /// <summary>Extracts goods and issues the TD22 or TD23 self-invoice. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("vat-register/extraction", Name = "bonded-warehouses.vat-register.extraction")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatRegisterDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Extract(
        [FromBody] JsonElement body,
        [FromServices] IValidator<VatExtractionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.ExtractAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.extractionEmitted", "The extraction was recorded and the self-invoice was created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result.Entry, message));
    }

    /// <summary>Exports a register as CSV or PDF, with the filters of its list.</summary>
    /// <param name="dataset">The register.</param>
    /// <param name="format">csv or pdf.</param>
    /// <param name="lots">The MRN lot filters.</param>
    /// <param name="filter">The other filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("exports/{dataset:regex(^(mrn-lots|cgu-ledger|vat-register|aeo-audits)$)}.{format:regex(^(csv|pdf)$)}", Name = "bonded-warehouses.exports")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Export(
        string dataset,
        string format,
        [FromQuery] BondedMrnLotFilter lots,
        [FromQuery] BondedRegisterFilter filter,
        CancellationToken cancellationToken)
    {
        const int MaxRows = 5000;
        var query = new ExportBondedDatasetQuery(
            dataset,
            format,
            BondedRegisterQueries.Lots(lots) with { Page = 1, PerPage = MaxRows },
            BondedRegisterQueries.Ledger(filter) with { Page = 1, PerPage = MaxRows },
            BondedRegisterQueries.Register(filter) with { Page = 1, PerPage = MaxRows },
            BondedRegisterQueries.Audits(filter) with { Page = 1, PerPage = MaxRows });
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
