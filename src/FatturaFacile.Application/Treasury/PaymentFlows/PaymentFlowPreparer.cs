// <copyright file="PaymentFlowPreparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>
/// Normalizes a payment file body and checks it against the rules of its flow and the duplicates (Laravel "PaymentFlowService").
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="lines">The stored payments.</param>
/// <param name="batches">The batches.</param>
/// <param name="currentUser">The current user.</param>
public sealed class PaymentFlowPreparer(
    IRepository<BankAccount> bankAccounts,
    IRepository<PaymentLine> lines,
    IRepository<PaymentBatch> batches,
    ICurrentUserService currentUser)
{
    /// <summary>Prepares a body that passed the form rules.</summary>
    /// <param name="request">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch header and payments.</returns>
    /// <exception cref="RequestValidationException">The payments break a rule of the flow or repeat another payment.</exception>
    public Task<PreparedPaymentFlow> PrepareAsync(IPaymentFlowRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PrepareCoreAsync(request, cancellationToken);
    }

    private static PaymentFlowLineInput Normalize(PaymentFlowLineInput line, string currency) => line with
    {
        RecipientIban = IbanChecks.Normalize(line.RecipientIban).Replace("-", string.Empty, StringComparison.Ordinal),
        Currency = string.IsNullOrWhiteSpace(line.Currency) ? currency : line.Currency.ToUpperInvariant(),
        EndToEndId = string.IsNullOrWhiteSpace(line.EndToEndId) ? "E2E-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant() : line.EndToEndId,
    };

    private static void Add(IDictionary<string, List<string>> issues, int index, string field, string message)
    {
        var path = "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + field;
        if (!issues.TryGetValue(path, out var messages))
        {
            issues[path] = messages = [];
        }

        messages.Add(message);
    }

    private static void CheckRepeats(IDictionary<string, List<string>> issues, IReadOnlyList<PaymentFlowLineInput> payments)
    {
        var invoices = new HashSet<Guid>();
        var identifications = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < payments.Count; index++)
        {
            if (payments[index].InvoiceId is { } invoice && !invoices.Add(invoice))
            {
                Add(issues, index, "invoice_id", "Another payment of this file already pays this invoice.");
            }

            if (!identifications.Add(payments[index].EndToEndId!))
            {
                Add(issues, index, "end_to_end_id", "The end-to-end identification repeats another payment of this file.");
            }
        }
    }

    private async Task CheckHeldAsync(IDictionary<string, List<string>> issues, IReadOnlyList<PaymentFlowLineInput> payments, CancellationToken cancellationToken)
    {
        var invoiceIds = payments.Where(p => p.InvoiceId is not null).Select(p => p.InvoiceId!.Value).Distinct().ToList();
        var identifications = payments.Select(p => p.EndToEndId!).Distinct(StringComparer.Ordinal).ToList();
        var held = await PaymentHoldReader.ReadAsync(lines, batches, invoiceIds, identifications, cancellationToken).ConfigureAwait(false);
        for (var index = 0; index < payments.Count; index++)
        {
            var payment = payments[index];
            if (held.FirstOrDefault(h => payment.InvoiceId is not null && h.Line.InvoiceId == payment.InvoiceId) is { Batch: { } invoiceBatch })
            {
                Add(issues, index, "invoice_id", $"This invoice is already in the payment batch {invoiceBatch}.");
            }

            if (held.FirstOrDefault(h => string.Equals(h.Line.EndToEndId, payment.EndToEndId, StringComparison.Ordinal)) is { Batch: { } batch })
            {
                Add(issues, index, "end_to_end_id", $"The end-to-end identification is already used by the payment batch {batch}.");
            }
        }
    }

    private async Task<PreparedPaymentFlow> PrepareCoreAsync(IPaymentFlowRequest request, CancellationToken cancellationToken)
    {
        var flow = PaymentFlowDefinition.Find(request.Flow.Value)!;
        var account = await bankAccounts.GetByIdAsync(request.BankAccountId.Value!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var currency = (request.Currency.Value ?? account.Currency).ToUpperInvariant();
        var payments = request.Lines.Value!.Select(l => Normalize(l, currency)).ToList();
        var cuc = string.IsNullOrWhiteSpace(request.Cuc.Value) ? null : request.Cuc.Value.Trim().ToUpperInvariant();
        var issues = PaymentFlowRules.Check(flow, account.Iban, payments, cuc);
        CheckRepeats(issues, payments);
        await CheckHeldAsync(issues, payments, cancellationToken).ConfigureAwait(false);
        if (issues.Count > 0)
        {
            throw new RequestValidationException(issues.ToDictionary(p => p.Key, p => (IReadOnlyList<string>)p.Value, StringComparer.Ordinal));
        }

        var draft = new PaymentBatchDraft(account, Reference: null, flow.PaymentMethod, flow.BatchFormat, request.ExecutionDate.Value!.Value, payments[0].Currency, currentUser.UserId)
        {
            PainVersion = flow.PainVersion,
            Configure = batch => batch.SetFlowOptions(flow.Flow, flow.RequiresCuc ? cuc : null, request.CategoryPurpose.Value, request.ChargeBearer.Value),
        };
        var drafts = payments.ConvertAll(p => new PaymentLineDraft(RecipientType: null, RecipientId: null, p.RecipientName!, p.RecipientIban!, p.RecipientBic, p.Amount!.Value, p.Currency, p.RemittanceReference, p.StructuredCreditorRef, p.InvoiceId) { EndToEndId = p.EndToEndId });
        return new PreparedPaymentFlow(flow, account, draft, drafts);
    }
}
