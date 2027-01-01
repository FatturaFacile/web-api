// <copyright file="SupplierPortalComplianceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The compliance dossiers of the suppliers and the emergency overrides.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalComplianceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the compliance of the suppliers with an onboarding.</summary>
    /// <param name="blocked">1 for the blocked ones, 0 for the compliant ones.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("compliance/suppliers", Name = "supplier-portal.compliance.suppliers")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ComplianceSuppliers([FromQuery] string? blocked, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListComplianceSuppliersQuery(Flag(blocked), page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lists documents by verification status.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="requirementId">The requirement.</param>
    /// <param name="verificationStatus">The status.</param>
    /// <param name="criticality">BLOCKING or WARNING.</param>
    /// <param name="expiringWithinDays">Days to expiry.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    [HttpGet("compliance/documents", Name = "supplier-portal.compliance.documents")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ComplianceDocuments([FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery(Name = "requirement_id")] Guid? requirementId, [FromQuery(Name = "verification_status")] string? verificationStatus, [FromQuery] string? criticality, [FromQuery(Name = "expiring_within_days")] int? expiringWithinDays, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListComplianceDocumentsQuery(supplierId, requirementId, verificationStatus, criticality, expiringWithinDays, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lists the standard document templates.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("compliance/catalogue", Name = "supplier-portal.compliance.catalogue")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ComplianceCatalogue(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetComplianceCatalogueQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lists the emergency overrides.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="active">1 for those in force.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("compliance/overrides", Name = "supplier-portal.compliance.overrides.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ComplianceOverridesIndex([FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery] string? active, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListComplianceOverridesQuery(supplierId, Flag(active) == true, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Grants an emergency override.</summary>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("compliance/overrides", Name = "supplier-portal.compliance.overrides.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ComplianceOverridesStore([FromBody] ComplianceOverrideInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new GrantComplianceOverrideCommand(input), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>Revokes an emergency override.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("compliance/overrides/{id:guid}/revoke", Name = "supplier-portal.compliance.overrides.revoke")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ComplianceOverridesRevoke(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RevokeOverrideInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new RevokeComplianceOverrideCommand(id, input?.Reason), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Gets the dossier of a supplier.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("suppliers/{supplierId:guid}/compliance", Name = "supplier-portal.compliance.dossier")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ComplianceDossier(Guid supplierId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSupplierDossierQuery(supplierId), cancellationToken).ConfigureAwait(false)));

    /// <summary>Gets every document of a supplier for a requirement.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="requirementId">The requirement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("suppliers/{supplierId:guid}/compliance/requirements/{requirementId:guid}/history", Name = "supplier-portal.compliance.history")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ComplianceHistory(Guid supplierId, Guid requirementId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListSupplierDossierHistoryQuery(supplierId, requirementId), cancellationToken).ConfigureAwait(false)));

    private static bool? Flag(string? value) => value switch
    {
        "1" or "true" => true,
        "0" or "false" => false,
        _ => null,
    };

    private async Task<IActionResult> SavedAsync<T>(T result, int status)
    {
        var message = await messages.TranslateAsync("supplier_portal.messages.saved", "Saved", HttpContext.RequestAborted).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(result, message));
    }
}
