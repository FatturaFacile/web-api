// <copyright file="SupplierPortalVendorRatingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The vendor rating of the suppliers, module "supplier_portal".</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal/vendor-rating")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalVendorRatingController(ISender mediator) : ControllerBase
{
    /// <summary>Every supplier with its current rating.</summary>
    /// <param name="search">Part of the name or code.</param>
    /// <param name="tier">A, B, C, BLOCKED or UNRATED.</param>
    /// <param name="minScore">Lowest score.</param>
    /// <param name="maxScore">Highest score.</param>
    /// <param name="sort">score, name, tier, delta or computed_at.</param>
    /// <param name="direction">asc or desc.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("dashboard", Name = "supplier-portal.vendor-rating.dashboard")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard(
        [FromQuery] string? search,
        [FromQuery] string? tier,
        [FromQuery(Name = "min_score")] string? minScore,
        [FromQuery(Name = "max_score")] string? maxScore,
        [FromQuery] string? sort,
        [FromQuery] string? direction,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListVendorRatingDashboardQuery(search, tier, Number(minScore), Number(maxScore), sort, direction, page, perPage), cancellationToken).ConfigureAwait(false);
        var envelope = ApiResponse.Paged(result.Page);
        return Ok(new VendorRatingDashboardResponse(Success: true, result.Page.Items, envelope.Meta, result.Distribution));
    }

    /// <summary>Rates every supplier now.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the number of suppliers rated.</returns>
    [HttpPost("recalculate", Name = "supplier-portal.vendor-rating.recalculate-all")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> RecalculateAll(CancellationToken cancellationToken) =>
        Accepted(new { queued = await mediator.Send(new RecalculateAllVendorRatingsCommand(), cancellationToken).ConfigureAwait(false) });

    /// <summary>The weights, thresholds and window.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("profile", Name = "supplier-portal.vendor-rating.profile.show")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetVendorRatingProfileQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Changes the weights, thresholds and window.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPut("profile", Name = "supplier-portal.vendor-rating.profile.update")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveProfile([FromBody] VendorRatingProfileInput input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new SaveVendorRatingProfileCommand(input), cancellationToken).ConfigureAwait(false)));

    /// <summary>The scorecard of a supplier.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("suppliers/{supplierId:guid}", Name = "supplier-portal.vendor-rating.suppliers.show")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Scorecard(Guid supplierId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetVendorScorecardQuery(supplierId), cancellationToken).ConfigureAwait(false)));

    /// <summary>The rating history of a supplier.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="trigger">EVENT, SCHEDULED or MANUAL.</param>
    /// <param name="from">Earliest period end.</param>
    /// <param name="to">Latest period end.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("suppliers/{supplierId:guid}/snapshots", Name = "supplier-portal.vendor-rating.suppliers.snapshots")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Snapshots(
        Guid supplierId,
        [FromQuery] string? trigger,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListVendorRatingSnapshotsQuery(supplierId, trigger, from, to, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Rates one supplier now.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the new snapshot.</returns>
    [HttpPost("suppliers/{supplierId:guid}/recalculate", Name = "supplier-portal.vendor-rating.suppliers.recalculate")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Recalculate(Guid supplierId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new RecalculateVendorRatingCommand(supplierId), cancellationToken).ConfigureAwait(false)));

    private static decimal? Number(string? value) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : null;
}
