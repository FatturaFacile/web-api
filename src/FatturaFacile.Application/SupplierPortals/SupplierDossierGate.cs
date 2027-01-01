// <copyright file="SupplierDossierGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Holds purchase orders and payments while a blocking document of the supplier is missing, refused or expired.</summary>
/// <param name="builder">The dossier.</param>
/// <param name="overrides">The overrides.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierDossierGate(
    SupplierDossierBuilder builder,
    IRepository<SupplierComplianceOverride> overrides,
    SupplierComplianceAudit audit,
    TimeProvider clock)
{
    /// <summary>Checks the supplier, counting the use of an override that lets the operation through.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="scope">PURCHASE_ORDER or PAYMENT.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the documents that stop the operation; empty when it may go on.</returns>
    public Task<IReadOnlyList<string>> BlockersAsync(Supplier supplier, string scope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return BlockersCoreAsync(supplier, scope, cancellationToken);
    }

    private async Task<IReadOnlyList<string>> BlockersCoreAsync(Supplier supplier, string scope, CancellationToken cancellationToken)
    {
        var dossier = await builder.BuildAsync(supplier, cancellationToken).ConfigureAwait(false);
        if (!dossier.Summary.IsBlocked)
        {
            return [];
        }

        List<string> documents = [.. dossier.Summary.BlockingIssues.Select(i => $"{i.Code}:{i.Reason}")];
        var now = clock.GetUtcNow().UtcDateTime;
        var granted = await overrides.ListAsync(o => o.SupplierId == supplier.Id && o.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        var cover = granted
            .Where(o => o.ExpiresAt > now && SupplierPortalVocabulary.IsOneOf(o.Scope, scope, ComplianceScopes.Both))
            .OrderByDescending(o => o.ExpiresAt)
            .FirstOrDefault();
        if (cover is null)
        {
            return documents;
        }

        cover.UseCount++;
        cover.LastUsedAt = now;
        overrides.Update(cover);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["override_id"] = cover.Id, ["operation"] = scope, ["documents"] = documents };
        await audit.RecordAsync("SUPPLIER_COMPLIANCE_OVERRIDE_USED", nameof(Supplier), supplier.Id, details, cancellationToken).ConfigureAwait(false);
        return [];
    }
}
