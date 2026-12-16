// <copyright file="AssetReferenceLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>
/// Checks that the identifiers of an asset form belong to the company (Laravel "tenantOwns", "tenantMember" and "tenantExists"
/// rules): a record of another company reads as an invalid selection.
/// </summary>
/// <param name="categories">The categories.</param>
/// <param name="classes">The classes.</param>
/// <param name="locations">The locations.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="rates">The fiscal rates.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class AssetReferenceLookups(
    IRepository<AssetCategory> categories,
    IRepository<AssetClass> classes,
    IRepository<AssetLocation> locations,
    IRepository<TenantMembership> memberships,
    IRepository<CostCenter> costCenters,
    IRepository<FiscalDepreciationRate> rates,
    ITenantProvider tenants)
{
    /// <summary>Checks the references of a registration from a purchase document.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, AcquireAssetCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        return CheckCoreAsync(failures, command, cancellationToken);
    }

    /// <summary>Checks the operational class of an asset form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="classId">The class sent, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckClassAsync(ICollection<ValidationFailure> failures, Guid? classId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckClassCoreAsync(failures, classId, cancellationToken);
    }

    private static void Invalid(ICollection<ValidationFailure> failures, string field) =>
        ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, AcquireAssetCommand command, CancellationToken cancellationToken)
    {
        if (command.CategoryId.Value is { } category && !await categories.AnyAsync(c => c.Id == category, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "category_id");
        }

        await CheckClassCoreAsync(failures, command.AssetClassId.Value, cancellationToken).ConfigureAwait(false);
        if (command.LocationId.Value is { } location && !await locations.AnyAsync(l => l.Id == location, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "location_id");
        }

        if (command.CustodianUserId.Value is { } user && !await IsMemberAsync(user, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "custodian_user_id");
        }

        if (command.CostCenterId.Value is { } costCenter && !await costCenters.AnyAsync(c => c.Id == costCenter, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "cost_center_id");
        }

        if (command.FiscalRateId.Value is { } rate && !await rates.AnyAsync(r => r.Id == rate, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "fiscal_rate_id");
        }
    }

    private async Task CheckClassCoreAsync(ICollection<ValidationFailure> failures, Guid? classId, CancellationToken cancellationToken)
    {
        if (classId is { } id && !await classes.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "asset_class_id");
        }
    }

    private async Task<bool> IsMemberAsync(Guid userId, CancellationToken cancellationToken) =>
        tenants.TenantId is { } tenantId && await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
}
