// <copyright file="OriginDutyResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Adds origin and customs duty to the offers; the preferential rate needs an agreement and a valid proof.</summary>
/// <param name="statuses">The declared origins.</param>
/// <param name="documents">The proofs.</param>
/// <param name="links">The articles of the proofs.</param>
/// <param name="agreements">The free trade agreements.</param>
/// <param name="clock">The clock.</param>
public sealed class OriginDutyResolver(
    IRepository<SupplierOriginStatus> statuses,
    IRepository<SupplierOriginDocument> documents,
    IRepository<SupplierOriginDocumentItem> links,
    IRepository<FreeTradeAgreement> agreements,
    IDateTimeProvider clock)
{
    /// <summary>Runs the enrich async operation.</summary>
    /// <param name="offers">The offers.</param>
    /// <param name="destination">The destination.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the enrich async operation.</returns>
    public async Task<IReadOnlyList<ComparisonOffer>> EnrichAsync(IReadOnlyList<ComparisonOffer> offers, string? destination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(offers);
        if (offers.Count == 0)
        {
            return offers;
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var supplierIds = offers.Select(o => o.SupplierId).Distinct().ToList();
        var declared = (await statuses.ListAsync(s => supplierIds.Contains(s.SupplierId), cancellationToken).ConfigureAwait(false))
            .Where(s => (s.ValidFrom is null || s.ValidFrom <= today) && (s.ValidUntil is null || s.ValidUntil >= today))
            .ToList();
        var proofs = (await documents.ListAsync(d => supplierIds.Contains(d.SupplierId) && d.Status == CatalogVocabulary.DocumentActive, cancellationToken).ConfigureAwait(false))
            .Where(d => d.IssueDate <= today && (d.ValidUntil is null || d.ValidUntil >= today))
            .ToList();
        var proofIds = proofs.Select(d => d.Id).ToList();
        var covered = (await links.ListAsync(l => proofIds.Contains(l.DocumentId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.DocumentId, l => l.ItemId);
        var active = (await agreements.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false)).OrderBy(a => a.Code, StringComparer.Ordinal).ToList();
        return [.. offers.Select(offer =>
        {
            var status = declared.Find(s => s.SupplierId == offer.SupplierId && s.ItemId == offer.ItemId)
                ?? declared.Find(s => s.SupplierId == offer.SupplierId && s.ItemId is null);
            if (status is null)
            {
                return offer;
            }

            var result = offer with { OriginCountry = status.OriginCountry, DutyRatePercent = status.DutyRatePercent ?? 0m };
            if (string.Equals(status.PreferentialStatus, CatalogVocabulary.PreferentialNone, StringComparison.Ordinal) || status.PreferentialDutyRatePercent is not { } preferential)
            {
                return result;
            }

            var candidates = destination is null || string.Equals(destination, status.OriginCountry, StringComparison.OrdinalIgnoreCase)
                ? []
                : active.Where(a => a.PartnerCountries.Contains(status.OriginCountry, StringComparer.OrdinalIgnoreCase) && a.PartnerCountries.Contains(destination, StringComparer.OrdinalIgnoreCase)).ToList();
            var agreement = candidates.Find(a => string.Equals(a.Code, status.AgreementCode, StringComparison.Ordinal)) ?? candidates.FirstOrDefault();
            if (agreement is null)
            {
                return result with { OriginWarning = "no_agreement" };
            }

            if (string.Equals(status.PreferentialStatus, CatalogVocabulary.PreferentialClaimed, StringComparison.Ordinal))
            {
                return result with { OriginWarning = "certificate_missing" };
            }

            var proven = proofs.Exists(d => d.SupplierId == offer.SupplierId
                && (d.AgreementCode is null || string.Equals(d.AgreementCode, agreement.Code, StringComparison.Ordinal))
                && d.DocumentType switch
                {
                    CatalogVocabulary.DocumentRex => agreement.SupportsRex,
                    CatalogVocabulary.DocumentApprovedExporter => agreement.SupportsApprovedExporter,
                    _ => true,
                }
                && (!covered[d.Id].Any() || covered[d.Id].Contains(offer.ItemId)));
            return proven
                ? result with { DutyRatePercent = preferential, PreferentialApplied = true }
                : result with { OriginWarning = "certificate_missing_or_expired" };
        })];
    }
}
