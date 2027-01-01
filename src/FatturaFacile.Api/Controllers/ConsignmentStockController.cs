// <copyright file="ConsignmentStockController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ConsignmentStock;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The lot positions with the 365 day tracker, the register of Art. 50 and the consignment reports, module "consignment_stock".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/consignment-stock")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ConsignmentStockController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The access module.</summary>
    public const string Module = "consignment_stock";

    /// <summary>The page number of a query string value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The page, at least 1.</returns>
    [NonAction]
    public static int PageOf(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var page) ? Math.Max(page, 1) : 1;

    /// <summary>The page size of a query string value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The size, between 1 and 100.</returns>
    [NonAction]
    public static int SizeOf(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var size) ? Math.Clamp(size, 1, 100) : 25;

    /// <summary>The dashboard figures.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dashboard", Name = "consignment-stock.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ConsignmentDashboardDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetConsignmentDashboardQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>The valuation split: balance sheet versus insurance only.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("valuation", Name = "consignment-stock.valuation")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ConsignmentValuationDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Valuation(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetConsignmentValuationQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>The Min-Max restock suggestions.</summary>
    /// <param name="agreementId">Agreement filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("replenishment-suggestions", Name = "consignment-stock.replenishment")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsignmentReplenishmentDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Replenishment([FromQuery(Name = "agreement_id")] Guid? agreementId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListConsignmentReplenishmentQuery(agreementId), cancellationToken).ConfigureAwait(false)));

    /// <summary>The register of Art. 50 co. 5-bis DL 331/1993.</summary>
    /// <param name="agreementId">Agreement filter.</param>
    /// <param name="partnerId">Partner filter.</param>
    /// <param name="movementType">Movement filter.</param>
    /// <param name="intrastatSection">INTRA section filter.</param>
    /// <param name="from">First day.</param>
    /// <param name="to">Last day.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size, at most 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("register", Name = "consignment-stock.register")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsignmentRegisterEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One parameter per query string filter.")]
    public async Task<IActionResult> Register(
        [FromQuery(Name = "agreement_id")] Guid? agreementId,
        [FromQuery(Name = "partner_id")] Guid? partnerId,
        [FromQuery(Name = "movement_type")] string? movementType,
        [FromQuery(Name = "intrastat_section")] string? intrastatSection,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var query = new ListConsignmentRegisterQuery(agreementId, partnerId, movementType, intrastatSection, from, to, PageOf(page), SizeOf(perPage));
        return Ok(ApiResponse.Paged(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The register as a CSV or PDF file.</summary>
    /// <param name="agreementId">Agreement filter.</param>
    /// <param name="partnerId">Partner filter.</param>
    /// <param name="movementType">Movement filter.</param>
    /// <param name="intrastatSection">INTRA section filter.</param>
    /// <param name="from">First day.</param>
    /// <param name="to">Last day.</param>
    /// <param name="format">"csv" (default) or "pdf".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("register/export", Name = "consignment-stock.register.export")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One parameter per query string filter.")]
    public async Task<IActionResult> Export(
        [FromQuery(Name = "agreement_id")] Guid? agreementId,
        [FromQuery(Name = "partner_id")] Guid? partnerId,
        [FromQuery(Name = "movement_type")] string? movementType,
        [FromQuery(Name = "intrastat_section")] string? intrastatSection,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? format,
        CancellationToken cancellationToken)
    {
        var filter = new ListConsignmentRegisterQuery(agreementId, partnerId, movementType, intrastatSection, from, to, 1, 100);
        var file = await mediator.Send(new ExportConsignmentRegisterQuery(filter, format), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>The lot positions with their traffic light.</summary>
    /// <param name="agreementId">Agreement filter.</param>
    /// <param name="productId">Product filter.</param>
    /// <param name="status">Status filter.</param>
    /// <param name="direction">Direction filter.</param>
    /// <param name="trafficLight">Traffic light filter.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size, at most 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("lots", Name = "consignment-stock.lots.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsignmentLotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One parameter per query string filter.")]
    public async Task<IActionResult> Lots(
        [FromQuery(Name = "agreement_id")] Guid? agreementId,
        [FromQuery(Name = "product_id")] Guid? productId,
        [FromQuery] string? status,
        [FromQuery] string? direction,
        [FromQuery(Name = "traffic_light")] string? trafficLight,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var query = new ListConsignmentLotsQuery(agreementId, productId, status, direction, trafficLight, PageOf(page), SizeOf(perPage));
        return Ok(ApiResponse.Paged(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Invoices at once what is still open on a lot.</summary>
    /// <param name="id">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("lots/{id:guid}/force-invoice", Name = "consignment-stock.lots.force-invoice")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsignmentForceInvoiceResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ForceInvoice(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ForceInvoiceLotCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("CONSIGNMENT.MSG.invoiced", "Document generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>The history of the consumption declarations.</summary>
    /// <param name="agreementId">Agreement filter.</param>
    /// <param name="declarationType">Type filter.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size, at most 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("declarations", Name = "consignment-stock.declarations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsignmentDeclarationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Declarations(
        [FromQuery(Name = "agreement_id")] Guid? agreementId,
        [FromQuery(Name = "declaration_type")] string? declarationType,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var query = new ListConsignmentDeclarationsQuery(agreementId, declarationType, PageOf(page), SizeOf(perPage));
        return Ok(ApiResponse.Paged(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }
}
