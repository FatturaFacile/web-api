// <copyright file="SubscriptionInvoicer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The only door of the subscription engine to the invoicing (Laravel "SubscriptionInvoiceIssuer"): the invoice of a subscription and
/// the credit note of an invoice of a subscription, both made by the sales invoice engine, which numbers them from the gapless series,
/// issues them and posts them to the ledger. The caller saves.
/// </summary>
/// <param name="issuer">The invoice engine.</param>
/// <param name="notes">The credit and debit note engine.</param>
/// <param name="tenants">The companies.</param>
/// <param name="provider">The active company.</param>
public sealed class SubscriptionInvoicer(InvoiceIssuer issuer, CorrectiveNoteIssuer notes, IRepository<Tenant> tenants, ITenantProvider provider)
{
    /// <summary>The standard VAT rate of Italy.</summary>
    public const decimal ItalianVatRate = 22m;

    /// <summary>The standard VAT rate of Switzerland and Liechtenstein.</summary>
    public const decimal SwissVatRate = 8.10m;

    private static readonly Dictionary<string, string> PaymentMethods = new(StringComparer.Ordinal)
    {
        [SubscriptionPaymentMethods.SepaDirectDebit] = "MP19",
        [SubscriptionPaymentMethods.BankTransfer] = "MP05",
        [SubscriptionPaymentMethods.CreditCard] = "MP08",
        [SubscriptionPaymentMethods.Cash] = "MP01",
    };

    private string? _country;

    /// <summary>Gets the VAT rate of a line: its own, then the one of the plan, then the standard rate of the country of the company.</summary>
    /// <param name="item">The line, or <see langword="null"/>.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate, in percent.</returns>
    public Task<decimal> TaxRateAsync(SubscriptionItem? item, SubscriptionPlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return RunAsync();

        async Task<decimal> RunAsync()
        {
            if ((item?.TaxRate ?? plan.TaxRate) is { } rate)
            {
                return SubscriptionMoney.Round2(rate);
            }

            if (_country is null && provider.TenantId is { } tenantId)
            {
                _country = (await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false))?.Country ?? string.Empty;
            }

            return string.Equals(_country, "CH", StringComparison.Ordinal) || string.Equals(_country, "LI", StringComparison.Ordinal) ? SwissVatRate : ItalianVatRate;
        }
    }

    /// <summary>Creates and issues the invoice of a subscription.</summary>
    /// <param name="subscription">The subscription.</param>
    /// <param name="drafts">The lines.</param>
    /// <param name="date">The date of the invoice.</param>
    /// <param name="invoiceNotes">The notes of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice, tracked for insertion.</returns>
    public Task<Invoice> InvoiceAsync(Subscription subscription, IReadOnlyList<InvoiceLineDraft> drafts, DateOnly date, string invoiceNotes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subscription);
        ArgumentNullException.ThrowIfNull(drafts);
        return RunAsync();

        async Task<Invoice> RunAsync()
        {
            var overrides = new BillingOverrides
            {
                PaymentMethod = new Optional<string?>(PaymentMethods.GetValueOrDefault(subscription.PaymentMethod, "MP05")),
                Notes = new Optional<string?>(invoiceNotes),
            };
            var due = date.AddDays(subscription.PaymentTermsDays);
            await issuer.EnsureRateAsync(subscription.Currency, date, cancellationToken).ConfigureAwait(false);
            return await issuer.IssueAsync(
                subscription.CustomerId,
                InvoiceTypes.Standard,
                date,
                subscription.Currency,
                created => overrides.Apply(created, due, invoiceNotes),
                drafts,
                cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Issues a credit note on an issued invoice of a subscription (the refund of an unused period).</summary>
    /// <param name="original">The invoice.</param>
    /// <param name="lines">The lines of the credit note.</param>
    /// <param name="date">The date of the credit note.</param>
    /// <param name="creditNotes">The notes of the credit note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credit note, tracked for insertion.</returns>
    public Task<Invoice> CreditNoteAsync(Invoice original, IReadOnlyList<InvoiceLineInput> lines, DateOnly date, string creditNotes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(original);
        ArgumentNullException.ThrowIfNull(lines);
        return notes.IssueAsync(new CorrectiveNoteRequest(original.Id, CorrectiveNoteKind.Credit, date, DueDate: null, creditNotes, lines), cancellationToken);
    }
}
