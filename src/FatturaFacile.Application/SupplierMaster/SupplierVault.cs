// <copyright file="SupplierVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads the certificate vault of a supplier.</summary>
/// <param name="documents">The documents.</param>
/// <param name="profiles">The master data.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class SupplierVault(IRepository<SupplierDocument> documents, IRepository<SupplierMasterProfile> profiles, ITenantCalendar calendar)
{
    /// <summary>Gets today in the calendar of the tenant.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Today.</returns>
    public Task<DateOnly> TodayAsync(CancellationToken cancellationToken) => calendar.TodayAsync(cancellationToken);

    /// <summary>Reads the master data of a supplier.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile, or <see langword="null"/>.</returns>
    public async Task<SupplierMasterProfile?> ProfileAsync(Guid supplierId, CancellationToken cancellationToken) =>
        (await profiles.ListAsync(p => p.SupplierId == supplierId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>Reads the country, the matrix and the blocking issues of a supplier.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state of the vault.</returns>
    public Task<VaultState> ReadAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return ReadCoreAsync(supplier, cancellationToken);
    }

    private async Task<VaultState> ReadCoreAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        var profile = await ProfileAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        var id = supplier.Id;
        var held = await documents.ListAsync(d => d.SupplierId == id, cancellationToken).ConfigureAwait(false);
        var country = CertificationRules.Country(profile?.CountryCode, supplier.VatNumber);
        var day = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var matrix = CertificationRules.Matrix(held, country, day);
        var exempt = profile is not null && SupplierMasterRules.ExemptSupplierTypes.Contains(profile.SupplierType, StringComparer.Ordinal);
        return new VaultState(country, matrix, exempt ? [] : CertificationRules.BlockingIssues(matrix));
    }
}
