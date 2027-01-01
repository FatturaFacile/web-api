// <copyright file="SupplierMasterRegistryController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The supplier master policy, registry, export, identifier checks and registry lookups (module "procurement").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SupplierMasterRoute.Base)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierMasterRegistryController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Shows the rating and block policy.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings", Name = "supplier-master.settings.show")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    [ProducesResponseType<ApiResponse<RatingSettingsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SettingsShow(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRatingSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the rating and block policy.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings", Name = "supplier-master.settings.update")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RatingSettingsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SettingsUpdate([FromBody] RatingSettingsInput body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateRatingSettingsCommand(body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Exports the registry as CSV, XLSX or PDF.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="format">The format.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("export", Name = "supplier-master.export")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    public Task<IActionResult> Export([FromQuery] RegistryQueryParameters filters, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ExportCoreAsync(filters, format, cancellationToken);
    }

    /// <summary>Lists the certificate types by country.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("certification-types", Name = "supplier-master.certification-types")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    public async Task<IActionResult> CertificationTypes(CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(SupplierMasterRules.DocumentTypes, message));
    }

    /// <summary>Validates a fiscal or banking identifier.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("validate-identifier", Name = "supplier-master.validate-identifier")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, object>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ValidateIdentifier([FromBody] ValidateIdentifierQuery body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Looks a company up in Zefix.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("lookups/zefix", Name = "supplier-master.lookups.zefix")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ZefixLookupResult>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> LookupsZefix([FromBody] LookupZefixCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Checks a VAT number with VIES.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("lookups/vies", Name = "supplier-master.lookups.vies")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ViesLookupResult>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> LookupsVies([FromBody] LookupViesCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the supplier registry.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The perPage.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("suppliers", Name = "supplier-master.suppliers.index")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    [ProducesResponseType<RegistryPage>(StatusCodes.Status200OK)]
    public Task<IActionResult> SuppliersIndex([FromQuery] RegistryQueryParameters filters, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return SuppliersIndexCoreAsync(filters, page, perPage, cancellationToken);
    }

    /// <summary>Shows the master data of a supplier.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("suppliers/{id:guid}/profile", Name = "supplier-master.suppliers.profile")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    [ProducesResponseType<ApiResponse<SupplierProfileView>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SuppliersProfile(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSupplierProfileQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the master data of a supplier.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("suppliers/{id:guid}/profile", Name = "supplier-master.suppliers.profile.update")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierProfileView>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SuppliersProfileUpdate(Guid id, [FromBody] SupplierProfileInput body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveSupplierProfileCommand(id, body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> ExportCoreAsync(RegistryQueryParameters filters, string? format, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportSupplierRegistryQuery(filters.ToFilter(), format ?? "csv"), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> SuppliersIndexCoreAsync(RegistryQueryParameters filters, int? page, int? perPage, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new ListSupplierRegistryQuery(filters.ToFilter(), page, perPage), cancellationToken).ConfigureAwait(false));
}
