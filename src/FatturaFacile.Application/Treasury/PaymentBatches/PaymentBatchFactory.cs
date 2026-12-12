// <copyright file="PaymentBatchFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Creates payment batches (Laravel "PaymentFactoryService::createBatch"): the supplier invoices must be cleared for payment, the batch
/// takes the total and the count of its lines, and the hash of the pain.001 preview is recorded. The changes are not saved here.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="lines">The payments.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="renderer">The pain.001 renderer.</param>
/// <param name="clock">The clock.</param>
public sealed class PaymentBatchFactory(
    IRepository<PaymentBatch> batches,
    IRepository<PaymentLine> lines,
    IRepository<PassiveInvoice> invoices,
    PaymentBatchXmlRenderer renderer,
    IDateTimeProvider clock)
{
    /// <summary>The pain.001 version new batches use.</summary>
    public const string DefaultPainVersion = "09";

    /// <summary>
    /// Creates a batch with its payments.
    /// </summary>
    /// <param name="draft">The header of the batch.</param>
    /// <param name="payments">The payments, at least one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch and its payments, not saved yet.</returns>
    /// <exception cref="FieldRuleViolationException">A supplier invoice is not cleared for payment, or the reference is in use.</exception>
    public Task<PaymentBatchResult> CreateAsync(PaymentBatchDraft draft, IReadOnlyList<PaymentLineDraft> payments, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(payments);
        return CreateCoreAsync(draft, payments, cancellationToken);
    }

    /// <summary>
    /// Checks that no supplier invoice is waiting for approval or was rejected: such an invoice cannot enter a payment file.
    /// </summary>
    /// <param name="invoiceIds">The supplier invoices of the payments.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the invoices are cleared.</returns>
    /// <exception cref="FieldRuleViolationException">An invoice is not cleared for payment.</exception>
    public Task AssertInvoicesClearedAsync(IEnumerable<Guid> invoiceIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoiceIds);
        return AssertClearedCoreAsync([.. invoiceIds.Distinct()], cancellationToken);
    }

    private static string RandomText(int length) => Guid.NewGuid().ToString("N")[..length].ToUpperInvariant();

    private static string FormatOf(PaymentBatchDraft draft, string method) =>
        draft.Format ?? (string.Equals(method, PaymentBatchMethods.SwissQrPain001, StringComparison.Ordinal) ? PaymentProposalFormats.IsoPain001Ch : PaymentProposalFormats.SepaPain001It);

    private async Task AssertClearedCoreAsync(List<Guid> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return;
        }

        var stored = await invoices.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var blocked = stored.Where(i => i.IsPaymentBlocked).Select(i => i.InvoiceNumber).Order(StringComparer.Ordinal).ToList();
        if (blocked.Count > 0)
        {
            throw TreasuryErrors.BatchInvoiceNotCleared(string.Join(", ", blocked));
        }
    }

    private async Task<PaymentBatchResult> CreateCoreAsync(PaymentBatchDraft draft, IReadOnlyList<PaymentLineDraft> payments, CancellationToken cancellationToken)
    {
        await AssertClearedCoreAsync([.. payments.Where(p => p.InvoiceId is not null).Select(p => p.InvoiceId!.Value).Distinct()], cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var reference = draft.Reference ?? string.Create(CultureInfo.InvariantCulture, $"PAY-{now:yyyyMMdd}-{RandomText(6)}");
        if (await batches.AnyAsync(b => b.BatchReference == reference, cancellationToken).ConfigureAwait(false))
        {
            throw TreasuryErrors.BatchReferenceTaken();
        }

        var method = draft.Method ?? PaymentBatchMethods.SepaCreditTransfer;
        var currency = draft.Currency ?? draft.Account.Currency;
        var batch = new PaymentBatch(draft.Account.Id, reference, method, FormatOf(draft, method), draft.PainVersion ?? DefaultPainVersion, draft.ExecutionDate, currency, draft.PreparedBy);
        draft.Configure?.Invoke(batch);
        var created = new List<PaymentLine>(payments.Count);
        var number = 0;
        foreach (var payment in payments)
        {
            number++;
            var line = new PaymentLine(
                batch.Id,
                number,
                payment.RecipientName,
                payment.RecipientIban.Replace(" ", string.Empty, StringComparison.Ordinal),
                Math.Round(payment.Amount, 2, MidpointRounding.AwayFromZero),
                payment.Currency ?? batch.Currency,
                "INSTR-" + RandomText(10),
                payment.EndToEndId ?? ("E2E-" + RandomText(12)),
                batch.ExecutionDate);
            line.SetReferences(payment.RecipientType ?? "supplier", payment.RecipientId, payment.RecipientBic, payment.RemittanceReference ?? "Payment for invoices", payment.StructuredCreditorRef, payment.InvoiceId);
            created.Add(line);
        }

        batch.SetTotals(created.Sum(l => l.Amount), created.Count);
        var preview = await renderer.RenderAsync(batch, created, draft.Account, PaymentBatchXmlRenderer.NewMessageId(batch.Id, now), cancellationToken).ConfigureAwait(false);
        batch.SetPreviewHash(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(preview))));
        await batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
        foreach (var line in created)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        return new PaymentBatchResult(batch, created);
    }
}
