// <copyright file="DossierWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>
/// Assembles and saves an enforcement dossier: the creditor, the debtor, the competent office, the claims, the notices sent for them and
/// their costs, then takes every item of the claim to level 3 (enforcement) in its dunning case (Laravel "DossierService::generate").
/// </summary>
/// <param name="parties">The resolver of the parties.</param>
/// <param name="noticeFinder">The finder of the notices of the claim.</param>
/// <param name="caseUpdater">The updater of the dunning cases.</param>
/// <param name="store">The store of the dossier.</param>
/// <param name="history">The history.</param>
public sealed class DossierWriter(DossierPartyResolver parties, DossierNoticeFinder noticeFinder, DossierCaseUpdater caseUpdater, DossierStore store, DunningHistory history)
{
    /// <summary>Creates and saves the dossier.</summary>
    /// <param name="selection">The debtor and the items of the claim.</param>
    /// <param name="policy">The policy the interest was calculated with.</param>
    /// <param name="claims">The claims.</param>
    /// <param name="officeId">The office chosen by the user, if any.</param>
    /// <param name="locale">The language of the request.</param>
    /// <param name="asOf">The day of the dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved dossier.</returns>
    public Task<DunningDossier> CreateAsync(OverdueSelection selection, ResolvedPolicy policy, IReadOnlyList<DossierClaim> claims, Guid? officeId, string locale, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(selection);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(claims);
        return CreateCoreAsync(selection, policy, claims, officeId, locale, asOf, cancellationToken);
    }

    private static bool WasSent(DunningNotice notice) =>
        string.Equals(notice.Status, DunningNoticeStatuses.Sent, StringComparison.Ordinal) || string.Equals(notice.Status, DunningNoticeStatuses.Delivered, StringComparison.Ordinal);

    private async Task<DunningDossier> CreateCoreAsync(OverdueSelection selection, ResolvedPolicy policy, IReadOnlyList<DossierClaim> claims, Guid? officeId, string locale, DateOnly asOf, CancellationToken cancellationToken)
    {
        var customer = selection.Customer;
        var itemIds = selection.Items.Select(i => i.Id).ToList();
        var found = await parties.ResolveAsync(customer, officeId, cancellationToken).ConfigureAwait(false);
        var sent = await noticeFinder.FindAsync(customer.Id, itemIds, cancellationToken).ConfigureAwait(false);
        var principal = InterestCalculator.Round2(claims.Sum(c => c.Principal));
        var interest = InterestCalculator.Round2(claims.Sum(c => c.Interest));
        var fee = InterestCalculator.Round2(sent.Where(WasSent).Sum(n => n.Fee));
        var office = found.Office;
        var snapshot = new DossierSnapshot(
            asOf,
            found.Creditor,
            found.Debtor,
            claims,
            [.. sent.Select(n => new DossierNoticeEntry(n.Number, n.Level, n.IssuedOn, n.Channel, n.Status, n.Total, n.Fee))],
            policy.Policy.InterestBasis);
        var dossier = new DunningDossier
        {
            CustomerId = customer.Id,
            Currency = selection.Currency,
            Principal = principal,
            Interest = interest,
            Fee = fee,
            Total = InterestCalculator.Round2(principal + interest + fee),
            Status = DunningDossierStatuses.Generated,
            OfficeId = office?.Id,
            OfficeSnapshot = office is null ? null : DunningJson.Write(new DossierOfficeSnapshot(office.Name, office.Address, office.PostalCode, office.City, office.Canton, office.Email)),
            ReceivableItemIds = DunningJson.Write(itemIds),
            Snapshot = DunningJson.Write(snapshot),
            Locale = locale,
        };
        await store.AddAsync(dossier, asOf, cancellationToken).ConfigureAwait(false);
        await caseUpdater.EnforceAsync(selection, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = dossier.Number, ["items"] = itemIds.Count };
        await history
            .RecordAsync(new DunningHistoryEntry(customer.Id, "dossier_generated", "dossier", dossier.Id, Level: 3, dossier.Total, dossier.Currency, details), cancellationToken)
            .ConfigureAwait(false);
        await store.SaveAsync(cancellationToken).ConfigureAwait(false);
        return dossier;
    }
}
