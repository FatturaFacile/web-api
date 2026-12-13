// <copyright file="ExportSddBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FiscalEngine.Xml;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.SddMandates;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="ExportSddBatchCommand"/>.</summary>
/// <param name="store">The batch store.</param>
/// <param name="batches">The batches.</param>
/// <param name="items">The debits.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="receivables">The receivables.</param>
/// <param name="notices">The advance notices.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The current tenant.</param>
/// <param name="log">The mandate log.</param>
/// <param name="schemas">The XML schema checks.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The aggregates the file reads.")]
public sealed class ExportSddBatchCommandHandler(
    SddBatchStore store,
    IRepository<SddCollectionBatch> batches,
    IRepository<SddCollectionItem> items,
    IRepository<SddMandate> mandates,
    IRepository<ReceivableOpenItem> receivables,
    IRepository<SddPreNotification> notices,
    IRepository<BankAccount> bankAccounts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    SddMandateStore log,
    IEnumerable<IXmlSchemaCheck> schemas,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExportSddBatchCommand, SddCollectionBatchDto>
{
    /// <inheritdoc/>
    public Task<SddCollectionBatchDto> Handle(ExportSddBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddCollectionBatchDto> HandleCoreAsync(ExportSddBatchCommand request, CancellationToken cancellationToken)
    {
        var batch = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(batch.Status, SddBatchStatuses.Exported, StringComparison.Ordinal))
        {
            return await store.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(batch.Status, SddBatchStatuses.Draft, StringComparison.Ordinal))
        {
            throw SddCollectionErrors.NotDraft();
        }

        var now = clock.UtcNow;
        SddCollectionDates.Require(batch.CollectionDate, DateOnly.FromDateTime(now));
        var account = await bankAccounts.GetByIdAsync(batch.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var rows = await store.ItemsAsync(batch.Id, cancellationToken).ConfigureAwait(false);
        var used = new Dictionary<Guid, SddMandate>();
        var transactions = new List<Pain008Transaction>(rows.Count);
        foreach (var item in rows)
        {
            var mandate = await mandates.GetByIdAsync(item.MandateId, cancellationToken).ConfigureAwait(false);
            var receivable = await receivables.GetByIdAsync(item.ReceivableItemId, cancellationToken).ConfigureAwait(false);
            if (mandate is null || receivable is null || !SddCandidateReader.IsCollectable(mandate, batch.CollectionDate))
            {
                throw SddCollectionErrors.MandateNotCollectable(mandate?.MandateReference ?? string.Empty);
            }

            if (!batch.PrenotificationWaived && !await IsNotifiedAsync(mandate, receivable, batch.CollectionDate, cancellationToken).ConfigureAwait(false))
            {
                throw SddCollectionErrors.NoticeMissing("items", receivable.DocumentNumber ?? string.Empty);
            }

            item.SequenceType = mandate.NextSequenceType;
            item.AnnouncedMandateReference = mandate.PreviousMandateReference;
            item.AnnouncedDebtorIban = mandate.PreviousDebtorIban;
            item.PriorCollectionDate = mandate.LastCollectionDate;
            items.Update(item);
            used[mandate.Id] = mandate;
            transactions.Add(new Pain008Transaction(
                item.EndToEndId,
                item.Amount,
                item.SequenceType,
                mandate.MandateReference,
                mandate.SignatureDate,
                mandate.DebtorName,
                mandate.DebtorIban,
                mandate.DebtorBic,
                item.RemittanceInfo,
                mandate.PreviousMandateReference,
                mandate.PreviousDebtorIban));
        }

        var messageId = "MSG" + now.ToString("yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture) + SddIdentifiers.Random(8);
        var creditor = string.IsNullOrWhiteSpace(tenant?.LegalName) ? account.BankName : tenant.LegalName;
        var xml = Pain008Builder.Build(new Pain008Message(
            messageId, now, batch.Scheme, batch.CollectionDate, creditor, account.Iban, account.BicSwift, batch.CreditorIdentifier, batch.CbiCuc, transactions));
        var errors = schemas.Single(s => string.Equals(s.Schema, "pain.008", StringComparison.Ordinal)).Errors(xml);
        if (errors.Count > 0)
        {
            throw SddCollectionErrors.InvalidFile(errors[0]);
        }

        foreach (var mandate in used.Values)
        {
            await MarkSubmittedAsync(mandate, batch.CollectionDate, rows.First(r => r.MandateId == mandate.Id).SequenceType, now, cancellationToken).ConfigureAwait(false);
        }

        batch.Status = SddBatchStatuses.Exported;
        batch.MessageId = messageId;
        batch.XmlContent = xml;
        batch.XmlSha256 = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(xml)));
        batch.ExportedAt = now;
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
    }

    private async Task<bool> IsNotifiedAsync(SddMandate mandate, ReceivableOpenItem receivable, DateOnly date, CancellationToken cancellationToken)
    {
        var receivableId = receivable.Id;
        var given = await notices.ListAsync(n => n.ReceivableItemId == receivableId, cancellationToken).ConfigureAwait(false);
        return given.Any(n => SddCandidateReader.Covers(n, mandate, receivable, date));
    }

    private async Task MarkSubmittedAsync(SddMandate mandate, DateOnly date, string sequence, DateTime now, CancellationToken cancellationToken)
    {
        var first = mandate.FirstSubmittedAt is null;
        mandate.FirstSubmittedAt ??= now;
        mandate.CollectionsCount++;
        mandate.LastCollectionDate = date;
        mandate.PreviousMandateReference = null;
        mandate.PreviousDebtorIban = null;
        mandates.Update(mandate);
        if (first)
        {
            await log.LogAsync(mandate, SddMandateEventTypes.FirstCollection, new { collection_date = date, sequence_type = sequence }, cancellationToken).ConfigureAwait(false);
        }
    }
}
