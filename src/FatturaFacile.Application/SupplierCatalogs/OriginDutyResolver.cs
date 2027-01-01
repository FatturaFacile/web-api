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
    public Task<IReadOnlyList<ComparisonOffer>> EnrichAsync(IReadOnlyList<ComparisonOffer> offers, string? destination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(offers);
        return offers.Count == 0 ? Task.FromResult(offers) : EnrichCoreAsync(offers, destination, cancellationToken);
    }

    private static bool Proves(SupplierOriginDocument document, ComparisonOffer offer, FreeTradeAgreement agreement, ILookup<Guid, Guid> covered)
    {
        var sameSupplier = document.SupplierId == offer.SupplierId;
        var sameAgreement = document.AgreementCode is null || string.Equals(document.AgreementCode, agreement.Code, StringComparison.Ordinal);
        var supported = document.DocumentType switch
        {
            CatalogVocabulary.DocumentRex => agreement.SupportsRex,
            CatalogVocabulary.DocumentApprovedExporter => agreement.SupportsApprovedExporter,
            _ => true,
        };
        var items = covered[document.Id].ToList();
        var coversItem = items.Count == 0 || items.Contains(offer.ItemId);
        return sameSupplier && sameAgreement && supported && coversItem;
    }

    private static bool Links(FreeTradeAgreement agreement, string origin, string destination) =>
        agreement.PartnerCountries.Contains(origin, StringComparer.OrdinalIgnoreCase)
        && agreement.PartnerCountries.Contains(destination, StringComparer.OrdinalIgnoreCase);

    private static ComparisonOffer Apply(ComparisonOffer offer, SupplierOriginStatus status, string? destination, OriginEvidence evidence)
    {
        var result = offer with { OriginCountry = status.OriginCountry, DutyRatePercent = status.DutyRatePercent ?? 0m };
        if (string.Equals(status.PreferentialStatus, CatalogVocabulary.PreferentialNone, StringComparison.Ordinal) || status.PreferentialDutyRatePercent is not { } preferential)
        {
            return result;
        }

        var domestic = destination is null || string.Equals(destination, status.OriginCountry, StringComparison.OrdinalIgnoreCase);
        var candidates = domestic ? [] : evidence.Agreements.Where(a => Links(a, status.OriginCountry, destination!)).ToList();
        var agreement = candidates.Find(a => string.Equals(a.Code, status.AgreementCode, StringComparison.Ordinal)) ?? candidates.FirstOrDefault();
        if (agreement is null)
        {
            return result with { OriginWarning = "no_agreement" };
        }

        var claimed = string.Equals(status.PreferentialStatus, CatalogVocabulary.PreferentialClaimed, StringComparison.Ordinal);
        var proven = !claimed && evidence.Proofs.Exists(d => Proves(d, offer, agreement, evidence.Covered));
        var missing = claimed ? "certificate_missing" : "certificate_missing_or_expired";
        return proven
            ? result with { DutyRatePercent = preferential, PreferentialApplied = true }
            : result with { OriginWarning = missing };
    }

    private async Task<IReadOnlyList<ComparisonOffer>> EnrichCoreAsync(IReadOnlyList<ComparisonOffer> offers, string? destination, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var supplierIds = offers.Select(o => o.SupplierId).Distinct().ToList();
        var declared = (await statuses.ListAsync(s => supplierIds.Contains(s.SupplierId), cancellationToken).ConfigureAwait(false))
            .Where(s => (s.ValidFrom is null || s.ValidFrom <= today) && (s.ValidUntil is null || s.ValidUntil >= today))
            .ToList();
        var proofs = (await documents.ListAsync(d => supplierIds.Contains(d.SupplierId) && d.Status == CatalogVocabulary.DocumentActive, cancellationToken).ConfigureAwait(false))
            .Where(d => d.IssueDate <= today && (d.ValidUntil is null || d.ValidUntil >= today))
            .ToList();
        var proofIds = proofs.ConvertAll(d => d.Id);
        var covered = (await links.ListAsync(l => proofIds.Contains(l.DocumentId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.DocumentId, l => l.ItemId);
        var active = (await agreements.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false)).OrderBy(a => a.Code, StringComparer.Ordinal).ToList();
        var evidence = new OriginEvidence(proofs, covered, active);
        var enriched = new List<ComparisonOffer>(offers.Count);
        foreach (var offer in offers)
        {
            var status = declared.Find(s => s.SupplierId == offer.SupplierId && s.ItemId == offer.ItemId)
                ?? declared.Find(s => s.SupplierId == offer.SupplierId && s.ItemId is null);
            enriched.Add(status is null ? offer : Apply(offer, status, destination, evidence));
        }

        return enriched;
    }

    private sealed record OriginEvidence(List<SupplierOriginDocument> Proofs, ILookup<Guid, Guid> Covered, List<FreeTradeAgreement> Agreements);
}
