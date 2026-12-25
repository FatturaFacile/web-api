// <copyright file="IntercompanyMirrorService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The life of a transaction link: creation from an issued document, mirroring, confirmation and reversal. The link and its
/// log belong to the tenant of the group; the supplier document is written in the books of the receiving entity.
/// </summary>
/// <param name="repositories">The links, the party links and the issued documents.</param>
/// <param name="documents">The supplier documents.</param>
/// <param name="settings">The group settings.</param>
/// <param name="log">The synchronisation log.</param>
/// <param name="tenantScope">The switch to the books of an entity.</param>
/// <param name="accounting">The accounting currency.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IntercompanyMirrorService(
    IntercompanyMirrorRepositories repositories,
    IntercompanyMirrorDocuments documents,
    IntercompanySettingsStore settings,
    IntercompanySyncLog log,
    MemberTenantScope tenantScope,
    AccountingCurrency accounting,
    IUnitOfWork unitOfWork)
{
    private const string FailureCode = "mirror_failed";
    private const string ErrorKeyPrefix = "intercompany.error.";

    private static readonly string[] MirrorCodes = [IntercompanyErrors.SourceMissing().Code, IntercompanyErrors.PartyLinkMissing().Code];

    /// <summary>Gets the kind of an issued document.</summary>
    /// <param name="invoice">The document.</param>
    /// <returns>The document type code.</returns>
    public static string KindOf(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return invoice switch
        {
            { InvoiceType: InvoiceTypes.CreditNote } => IntercompanyVocabulary.CreditNote,
            { DocumentType: "TD05" } => IntercompanyVocabulary.DebitNote,
            _ => IntercompanyVocabulary.Invoice,
        };
    }

    /// <summary>Gets the key that stops a document being linked twice.</summary>
    /// <param name="sourceTenantId">The issuing entity.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="kind">The document type.</param>
    /// <returns>The key.</returns>
    public static string IdempotencyKey(Guid sourceTenantId, Guid documentId, string kind)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"mirror|{kind}|{sourceTenantId:D}|{documentId:D}"));
        return "ic:" + Convert.ToHexStringLower(hash)[..40];
    }

    /// <summary>Links and mirrors the posted documents that a customer party link covers and that have no link yet.</summary>
    /// <param name="group">The group.</param>
    /// <param name="entities">The entities of the group.</param>
    /// <param name="from">The first document date.</param>
    /// <param name="to">The last document date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new links and how many documents were already linked.</returns>
    public Task<(IReadOnlyList<IntercompanyTransactionLink> Links, int Skipped)> ScanAsync(
        ConsolidationGroup group,
        IReadOnlyList<Guid> entities,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(entities);
        return ScanCoreAsync(group, entities, from, to, cancellationToken);
    }

    /// <summary>Links and mirrors one issued document. A document that already has its mirror is left as it is.</summary>
    /// <param name="group">The group.</param>
    /// <param name="party">The customer party link that covers the document.</param>
    /// <param name="invoice">The issued document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link, failed when the mirror could not be made.</returns>
    public Task<IntercompanyTransactionLink> MirrorIssuedAsync(ConsolidationGroup group, IntercompanyPartyLink party, Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(party);
        ArgumentNullException.ThrowIfNull(invoice);
        return MirrorIssuedCoreAsync(group, party, invoice, cancellationToken);
    }

    /// <summary>Creates the mirror of a link, or retries a failed one. A link that has its mirror is returned as it is.</summary>
    /// <param name="group">The group.</param>
    /// <param name="link">The tracked link.</param>
    /// <param name="mode">Draft or confirmed; the setting of the group when absent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link, failed when the mirror could not be made.</returns>
    public Task<IntercompanyTransactionLink> ApplyAsync(ConsolidationGroup group, IntercompanyTransactionLink link, string? mode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(link);
        return ApplyCoreAsync(group, link, mode, cancellationToken);
    }

    /// <summary>Posts a draft mirror.</summary>
    /// <param name="link">The tracked link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the mirror is posted.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">When the state or the version does not allow the change.</exception>
    public Task ConfirmAsync(IntercompanyTransactionLink link, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        return ConfirmCoreAsync(link, cancellationToken);
    }

    /// <summary>Reverses the mirror of a link. A reversed link is left as it is.</summary>
    /// <param name="link">The tracked link.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the link is reversed.</returns>
    public Task ReverseAsync(IntercompanyTransactionLink link, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        return ReverseCoreAsync(link, reason, cancellationToken);
    }

    private static Dictionary<string, object?> Context(params (string Key, object? Value)[] entries) =>
        entries.ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal);

    private static void Confirmed(IntercompanyTransactionLink link)
    {
        link.Status = IntercompanyVocabulary.Confirmed;
        link.MirrorStatus = IntercompanyVocabulary.Confirmed;
        link.ErrorMessage = null;
    }

    private async Task<(IReadOnlyList<IntercompanyTransactionLink> Links, int Skipped)> ScanCoreAsync(
        ConsolidationGroup group,
        IReadOnlyList<Guid> entities,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken)
    {
        var parties = await repositories.PartyLinks.ListAsync(p => p.GroupId == group.Id && p.Role == IntercompanyVocabulary.Customer, cancellationToken).ConfigureAwait(false);
        var created = new List<IntercompanyTransactionLink>();
        var skipped = 0;
        foreach (var party in parties.Where(p => entities.Contains(p.EntityTenantId) && entities.Contains(p.CounterpartyTenantId)).OrderBy(p => p.CreatedAt))
        {
            foreach (var invoice in await IssuedAsync(party, from, to, cancellationToken).ConfigureAwait(false))
            {
                var key = IdempotencyKey(party.EntityTenantId, invoice.Id, KindOf(invoice));
                if (await repositories.Links.AnyAsync(l => l.IdempotencyKey == key, cancellationToken).ConfigureAwait(false))
                {
                    skipped++;
                    continue;
                }

                var link = await LinkAsync(group, party, invoice, key, cancellationToken).ConfigureAwait(false);
                created.Add(await ApplyAsync(group, link, mode: null, cancellationToken).ConfigureAwait(false));
            }
        }

        return (created, skipped);
    }

    private async Task<IntercompanyTransactionLink> MirrorIssuedCoreAsync(ConsolidationGroup group, IntercompanyPartyLink party, Invoice invoice, CancellationToken cancellationToken)
    {
        var key = IdempotencyKey(party.EntityTenantId, invoice.Id, KindOf(invoice));
        var existing = (await repositories.Links.ListAsync(l => l.IdempotencyKey == key, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var link = existing is null
            ? await LinkAsync(group, party, invoice, key, cancellationToken).ConfigureAwait(false)
            : await repositories.Links.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        return await ApplyAsync(group, link, mode: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IntercompanyTransactionLink> ApplyCoreAsync(ConsolidationGroup group, IntercompanyTransactionLink link, string? mode, CancellationToken cancellationToken)
    {
        var chosen = mode ?? (await settings.ForGroupAsync(group, cancellationToken).ConfigureAwait(false)).MirrorMode;
        var mirrored = link.MirrorDocumentId is not null && !string.Equals(link.Status, IntercompanyVocabulary.Failed, StringComparison.Ordinal);
        if (mirrored || string.Equals(link.Status, IntercompanyVocabulary.Reversed, StringComparison.Ordinal))
        {
            return link;
        }

        try
        {
            await DraftAsync(link, chosen, cancellationToken).ConfigureAwait(false);
            return link;
        }
        catch (DomainException exception)
        {
            return await FailAsync(link.Id, exception, cancellationToken).ConfigureAwait(false);
        }
    }

    private Task ConfirmCoreAsync(IntercompanyTransactionLink link, CancellationToken cancellationToken)
    {
#pragma warning disable IDE0046 // The guard reads better than a conditional around the whole step.
        if (link.MirrorDocumentId is not { } documentId || !string.Equals(link.Status, IntercompanyVocabulary.Drafted, StringComparison.Ordinal))
        {
            throw IntercompanyErrors.MirrorNotDraft();
        }

#pragma warning restore IDE0046

        return AtomicallyAsync(
            async () =>
            {
                _ = await PostAsync(link.MirrorTenantId, documentId, cancellationToken).ConfigureAwait(false);
                Confirmed(link);
                link.Version++;
                await log.RecordAsync(link, IntercompanyVocabulary.MirrorConfirmed, Context(("mirror_document_id", documentId)), cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            },
            cancellationToken);
    }

    private async Task ReverseCoreAsync(IntercompanyTransactionLink link, string reason, CancellationToken cancellationToken)
    {
        if (string.Equals(link.Status, IntercompanyVocabulary.Reversed, StringComparison.Ordinal))
        {
            return;
        }

        await AtomicallyAsync(
            async () =>
            {
                var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason };
                if (link.MirrorDocumentId is not null)
                {
                    context["offset_document_id"] = await tenantScope.RunAsAsync(link.MirrorTenantId, () => documents.RemoveAsync(link, cancellationToken)).ConfigureAwait(false);
                }

                link.Status = IntercompanyVocabulary.Reversed;
                link.ErrorMessage = null;
                link.Version++;
                await log.RecordAsync(link, IntercompanyVocabulary.MirrorReversed, context, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            },
            cancellationToken).ConfigureAwait(false);
    }

    private Task<bool> PostAsync(Guid tenantId, Guid documentId, CancellationToken cancellationToken) =>
        tenantScope.RunAsAsync(tenantId, async () =>
        {
            await documents.PostAsync(documentId, cancellationToken).ConfigureAwait(false);
            return true;
        });

    private Task<IReadOnlyList<Invoice>> IssuedAsync(IntercompanyPartyLink party, DateOnly? from, DateOnly? to, CancellationToken cancellationToken) =>
        tenantScope.RunAsAsync<IReadOnlyList<Invoice>>(party.EntityTenantId, async () =>
        {
            var first = from ?? DateOnly.MinValue;
            var last = to ?? DateOnly.MaxValue;
            var rows = await repositories.Invoices.ListAsync(
                i => i.ContactId == party.ContactId
                    && i.Status == InvoiceStatuses.Posted
                    && i.InvoiceType != InvoiceTypes.Proforma,
                cancellationToken).ConfigureAwait(false);
            return [.. rows.Where(i => i.Date >= first && i.Date <= last).OrderBy(i => i.Date).ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal)];
        });

    private async Task<IntercompanyTransactionLink> LinkAsync(ConsolidationGroup group, IntercompanyPartyLink party, Invoice invoice, string key, CancellationToken cancellationToken)
    {
        var link = new IntercompanyTransactionLink
        {
            GroupId = group.Id,
            PairId = Guid.CreateVersion7(),
            IdempotencyKey = key,
            DocumentType = KindOf(invoice),
            SourceTenantId = party.EntityTenantId,
            SourceDocumentId = invoice.Id,
            SourceDocumentNumber = invoice.InvoiceNumber,
            MirrorTenantId = party.CounterpartyTenantId,
            Currency = invoice.Currency,
            NetAmount = invoice.TotalNet,
            TaxAmount = invoice.TotalTax,
            GrossAmount = invoice.TotalGross,
            DocumentDate = invoice.Date,
        };
        link.AssignTenant(group.TenantId);
        await repositories.Links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return link;
    }

    private Task DraftAsync(IntercompanyTransactionLink link, string mode, CancellationToken cancellationToken)
    {
        return AtomicallyAsync(
            async () =>
            {
                var source = await tenantScope.RunAsAsync(link.SourceTenantId, () => SourceAsync(link.SourceDocumentId, cancellationToken)).ConfigureAwait(false)
                    ?? throw IntercompanyErrors.SourceMissing();
                var supplier = (await repositories.PartyLinks.ListAsync(
                    p => p.GroupId == link.GroupId
                        && p.EntityTenantId == link.MirrorTenantId
                        && p.CounterpartyTenantId == link.SourceTenantId
                        && p.Role == IntercompanyVocabulary.Supplier,
                    cancellationToken).ConfigureAwait(false)).FirstOrDefault()
                    ?? throw IntercompanyErrors.PartyLinkMissing();
                var passive = await tenantScope.RunAsAsync(link.MirrorTenantId, () => documents.CreateAsync(link, source, supplier.ContactId, cancellationToken)).ConfigureAwait(false);

                link.MirrorDocumentId = passive.Id;
                link.MirrorDocumentNumber = passive.InvoiceNumber;
                link.MirrorStatus = IntercompanyVocabulary.Draft;
                link.Status = IntercompanyVocabulary.Drafted;
                link.ErrorMessage = null;
                link.Version++;
                await log.RecordAsync(link, IntercompanyVocabulary.MirrorCreated, Context(("mirror_document_id", passive.Id), ("mode", mode)), cancellationToken, link.GrossAmount).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

                if (string.Equals(mode, IntercompanyVocabulary.Confirmed, StringComparison.Ordinal))
                {
                    _ = await PostAsync(link.MirrorTenantId, passive.Id, cancellationToken).ConfigureAwait(false);
                    Confirmed(link);
                    await log.RecordAsync(link, IntercompanyVocabulary.MirrorConfirmed, Context(("mirror_document_id", passive.Id)), cancellationToken).ConfigureAwait(false);
                    _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                }
            },
            cancellationToken);
    }

    /// <summary>Runs work in a transaction; an already open one, such as that of a transfer pricing run, is joined.</summary>
    /// <param name="work">The work.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the work is done.</returns>
    private async Task AtomicallyAsync(Func<Task> work, CancellationToken cancellationToken)
    {
        if (unitOfWork.HasActiveTransaction)
        {
            await work().ConfigureAwait(false);
            return;
        }

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await work().ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<IntercompanySourceDocument?> SourceAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var invoice = (await repositories.Invoices.ListAsync(i => i.Id == documentId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return invoice is null ? null : new IntercompanySourceDocument(invoice, await accounting.CodeAsync(cancellationToken).ConfigureAwait(false));
    }

    private async Task<IntercompanyTransactionLink> FailAsync(Guid linkId, DomainException exception, CancellationToken cancellationToken)
    {
        unitOfWork.DiscardChanges();
        var link = await repositories.Links.GetByIdAsync(linkId, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        var message = exception is RequestValidationException invalid
            ? string.Join(' ', invalid.Errors.SelectMany(e => e.Value))
            : exception.Message;
        message = message.Length > IntercompanyTransactionLink.ErrorMaxLength ? message[..IntercompanyTransactionLink.ErrorMaxLength] : message;
        var code = MirrorCodes.Contains(exception.Code, StringComparer.Ordinal) ? exception.Code : FailureCode;
        link.Status = IntercompanyVocabulary.Failed;
        link.ErrorMessage = message;
        link.Version++;
        await log.RecordAsync(link, IntercompanyVocabulary.Error, Context(("message", message)), cancellationToken, messageKey: ErrorKeyPrefix + code).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return link;
    }
}
