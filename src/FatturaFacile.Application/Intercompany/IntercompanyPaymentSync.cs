// <copyright file="IntercompanyPaymentSync.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Carries the settlement of an intercompany document to its mirror. Applying the same payment twice changes nothing.
/// </summary>
/// <param name="invoices">The issued documents.</param>
/// <param name="settings">The group settings.</param>
/// <param name="netted">The netted amounts.</param>
/// <param name="mirrors">The writer of the mirror.</param>
/// <param name="log">The synchronisation log.</param>
/// <param name="tenantScope">The switch to the books of an entity.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IntercompanyPaymentSync(
    IRepository<Invoice> invoices,
    IntercompanySettingsStore settings,
    IntercompanyNettedAmounts netted,
    IntercompanyMirrorPayments mirrors,
    IntercompanySyncLog log,
    MemberTenantScope tenantScope,
    IUnitOfWork unitOfWork)
{
    /// <summary>Carries the payment of the source of a link to its mirror. The active tenant owns the group.</summary>
    /// <param name="group">The group.</param>
    /// <param name="link">The tracked link.</param>
    /// <param name="enforceSetting">Whether a group with payment sync off is left alone.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the mirror is up to date.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">When the mirror does not exist or was reversed.</exception>
    public Task SyncAsync(ConsolidationGroup group, IntercompanyTransactionLink link, bool enforceSetting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(link);
        return SyncCoreAsync(group, link, enforceSetting, cancellationToken);
    }

    private static Dictionary<string, object?> Context(params (string Key, object? Value)[] entries) =>
        entries.ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal);

    private async Task SyncCoreAsync(ConsolidationGroup group, IntercompanyTransactionLink link, bool enforceSetting, CancellationToken cancellationToken)
    {
        var options = await settings.ForGroupAsync(group, cancellationToken).ConfigureAwait(false);
        if (enforceSetting && !options.SyncPayments)
        {
            return;
        }

        if (link.MirrorDocumentId is not { } mirrorId || string.Equals(link.Status, IntercompanyVocabulary.Reversed, StringComparison.Ordinal) || string.Equals(link.Status, IntercompanyVocabulary.Failed, StringComparison.Ordinal) || string.Equals(link.Status, IntercompanyVocabulary.Pending, StringComparison.Ordinal))
        {
            throw IntercompanyErrors.MirrorNotAvailable();
        }

        if (string.Equals(link.DocumentType, IntercompanyVocabulary.CreditNote, StringComparison.Ordinal))
        {
            return;
        }

        var source = await tenantScope.RunAsAsync(link.SourceTenantId, async () =>
            (await invoices.ListAsync(i => i.Id == link.SourceDocumentId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()).ConfigureAwait(false)
            ?? throw IntercompanyErrors.SourceMissing();
        var gross = Math.Abs(link.GrossAmount);
        var offset = (await netted.ForLinksAsync([link.Id], cancellationToken).ConfigureAwait(false)).GetValueOrDefault(link.Id);
        var paid = offset == 0m ? source.TotalPaid : Math.Min(gross, source.TotalPaid + offset);
        if (paid == link.SyncedPaidAmount)
        {
            return;
        }

        var settlement = IntercompanyPaymentRules.Settle(gross, paid, options.AmountTolerance);
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await mirrors.ApplyAsync(link.MirrorTenantId, mirrorId, settlement.Applied, cancellationToken).ConfigureAwait(false);
            link.SyncedPaidAmount = paid;
            link.PaymentStatus = settlement.State;
            link.PaidVariance = settlement.Variance;
            link.Version++;
            await log.RecordAsync(link, IntercompanyVocabulary.PaymentSynced, Context(("payment_status", settlement.State), ("applied", IntercompanyNumbers.Amount(settlement.Applied))), cancellationToken, paid).ConfigureAwait(false);
            if (settlement.Variance != 0m)
            {
                await log.RecordAsync(
                    link,
                    IntercompanyVocabulary.PaymentVariance,
                    Context(("variance", IntercompanyNumbers.Amount(settlement.Variance)), ("currency", link.Currency)),
                    cancellationToken,
                    settlement.Variance,
                    "intercompany.error.payment_variance").ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
