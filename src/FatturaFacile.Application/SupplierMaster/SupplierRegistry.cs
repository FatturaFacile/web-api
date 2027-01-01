// <copyright file="SupplierRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The filterable supplier registry (Laravel "SupplierRegistryQuery").</summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="profiles">The master data.</param>
/// <param name="documents">The certificates.</param>
/// <param name="evaluator">The eligibility evaluator.</param>
/// <param name="vault">The vault (today).</param>
public sealed class SupplierRegistry(
    IRepository<Supplier> suppliers,
    IRepository<SupplierMasterProfile> profiles,
    IRepository<SupplierDocument> documents,
    SupplierComplianceEvaluator evaluator,
    SupplierVault vault)
{
    /// <summary>Gets the rows that match, in order.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IReadOnlyList<RegistryRow>> RowsAsync(RegistryFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return RowsCoreAsync(filter, cancellationToken);
    }

    private static RegistryRow Row(Supplier s, SupplierMasterProfile? p, int expired, int expiring, bool blocked, List<string> reasons) =>
        new(
            s.Id,
            s.SupplierCode,
            s.CompanyName,
            p?.TradeName,
            CertificationRules.Country(p?.CountryCode, s.VatNumber),
            p?.SupplierType,
            s.Currency,
            s.VatNumber,
            p?.UidNumber,
            p?.PartitaIva,
            p?.CodiceFiscale,
            p?.Iban,
            p?.IsQrIban ?? false,
            s.QualificationStatus,
            MasterStatusMap.Master(s.QualificationStatus),
            s.RatingScore,
            s.RatingScore is null ? null : s.Rating,
            expired,
            expiring,
            blocked,
            reasons);

    private static bool Matches(Supplier s, SupplierMasterProfile? profile, RegistryFilter filter) =>
        MatchesCountry(profile, filter.Country)
        && MatchesStatus(s, filter.QualificationStatus)
        && MatchesTier(s, filter.RatingTier)
        && MatchesTerm(s, filter.Search?.Trim());

    private static bool MatchesCountry(SupplierMasterProfile? profile, string? country) =>
        string.IsNullOrEmpty(country) || string.Equals(profile?.CountryCode, country, StringComparison.OrdinalIgnoreCase);

    private static bool MatchesStatus(Supplier s, string? status) =>
        string.IsNullOrEmpty(status) || MasterStatusMap.Procurement(status).Contains(s.QualificationStatus, StringComparer.Ordinal);

    private static bool MatchesTier(Supplier s, string? tier) =>
        string.IsNullOrEmpty(tier) || (s.RatingScore is not null && string.Equals(s.Rating, tier, StringComparison.OrdinalIgnoreCase));

    private static bool MatchesTerm(Supplier s, string? term) =>
        string.IsNullOrEmpty(term)
        || s.CompanyName.Contains(term, StringComparison.OrdinalIgnoreCase)
        || s.SupplierCode.Contains(term, StringComparison.OrdinalIgnoreCase)
        || (s.VatNumber ?? string.Empty).Contains(term, StringComparison.OrdinalIgnoreCase);

    private static List<RegistryRow> Sort(List<RegistryRow> rows, IReadOnlyList<Supplier> all, RegistryFilter filter)
    {
        var created = all.ToDictionary(s => s.Id, s => s.CreatedAt);
        Func<RegistryRow, object?> key = filter.Sort switch
        {
            "supplier_code" => r => r.SupplierCode,
            "rating_score" => r => r.RatingScore,
            "qualification_status" => r => r.QualificationStatus,
            "created_at" => r => created[r.Id],
            _ => r => r.CompanyName,
        };
        var ordered = string.Equals(filter.Direction, "desc", StringComparison.Ordinal)
            ? rows.OrderByDescending(key).ThenBy(r => r.Id)
            : rows.OrderBy(key).ThenBy(r => r.Id);
        return [.. ordered];
    }

    private async Task<IReadOnlyList<RegistryRow>> RowsCoreAsync(RegistryFilter filter, CancellationToken cancellationToken)
    {
        var today = await vault.TodayAsync(cancellationToken).ConfigureAwait(false);
        var limit = today.AddDays(SupplierMasterRules.ExpiringSoonDays);
        var master = (await profiles.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.SupplierId).ToDictionary(g => g.Key, g => g.First());
        var dated = (await documents.ListAsync(d => d.ExpiresAt != null, cancellationToken).ConfigureAwait(false)).ToLookup(d => d.SupplierId);
        var all = await suppliers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var rows = new List<RegistryRow>();
        foreach (var supplier in all.Where(s => Matches(s, master.GetValueOrDefault(s.Id), filter)))
        {
            var held = dated[supplier.Id].ToList();
            var expired = held.Count(d => d.ExpiresAt < today);
            var expiring = held.Count(d => d.ExpiresAt >= today && d.ExpiresAt <= limit);
            if ((string.Equals(filter.Certification, "expired", StringComparison.Ordinal) && expired == 0)
                || (string.Equals(filter.Certification, "expiring", StringComparison.Ordinal) && expiring == 0))
            {
                continue;
            }

            var evaluation = await evaluator.EvaluateAsync(supplier, SupplierMasterRules.IssueStage, cancellationToken).ConfigureAwait(false);
            var blocked = string.Equals(evaluation.Mode, "block", StringComparison.Ordinal) && evaluation.Issues.Count > 0 && evaluation.Override is null;
            if (filter.PoBlocked == true && !blocked)
            {
                continue;
            }

            var reasons = evaluation.Issues.Select(i => i.Code).Distinct(StringComparer.Ordinal).ToList();
            rows.Add(Row(supplier, master.GetValueOrDefault(supplier.Id), expired, expiring, blocked, reasons));
        }

        return Sort(rows, all, filter);
    }
}
