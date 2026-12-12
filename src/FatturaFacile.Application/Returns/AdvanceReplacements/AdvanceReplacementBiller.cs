// <copyright file="AdvanceReplacementBiller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Invoices the penalty of a defective unit that did not come back in time (Laravel "AdvanceReplacementService::billOverdue"): a
/// standard invoice to the customer with one line for the replacement unit, priced at the penalty of the replacement. The caller saves
/// the changes.
/// </summary>
/// <param name="replacements">The advance replacements.</param>
/// <param name="products">The products.</param>
/// <param name="contacts">The customers.</param>
/// <param name="issuer">The service that numbers and issues a sales document.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
public sealed class AdvanceReplacementBiller(
    IRepository<AdvanceReplacement> replacements,
    IRepository<CatalogProduct> products,
    IRepository<Contact> contacts,
    InvoiceIssuer issuer,
    IDateTimeProvider clock,
    IDocumentEventRecorder events)
{
    /// <summary>The days the penalty invoice takes to fall due.</summary>
    public const int InvoiceDueDays = 15;

    private const string FallbackProductName = "Replacement unit";

    private const decimal FallbackTaxRate = 22m;

    /// <summary>
    /// Invoices the penalty of an advance replacement.
    /// </summary>
    /// <param name="replacement">The advance replacement.</param>
    /// <param name="force">Whether the penalty is invoiced before the due date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the invoice is tracked.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The replacement is not pending or is not late yet.</exception>
    public Task BillAsync(AdvanceReplacement replacement, bool force, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(replacement);
        return BillCoreAsync(replacement, force, cancellationToken);
    }

    private static decimal Round(decimal value, int digits) => Math.Round(value, digits, MidpointRounding.AwayFromZero);

    private async Task BillCoreAsync(AdvanceReplacement replacement, bool force, CancellationToken cancellationToken)
    {
        if (!string.Equals(replacement.Status, AdvanceReplacementStatuses.PendingDefectiveReturn, StringComparison.Ordinal))
        {
            throw ReturnsErrors.Transition(replacement.Status, AdvanceReplacementStatuses.OverdueBilled);
        }

        var (today, _) = await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        if (!force && replacement.ReturnDueOn >= today)
        {
            throw ReturnsErrors.NotOverdue();
        }

        var product = await products.GetByIdAsync(replacement.ReplacementProductId, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(replacement.ContactId, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.UnknownCustomer();
        var unitPrice = replacement.PenaltyAmount > 0m
            ? Round(replacement.PenaltyAmount / replacement.Quantity, 4)
            : Round(product?.SalePrice ?? 0m, 4);
        var description = string.Create(
            CultureInfo.InvariantCulture,
            $"Charge for unreturned defective unit ({replacement.ReplacementNumber} - {product?.Name ?? FallbackProductName}, due {replacement.ReturnDueOn:yyyy-MM-dd})");
        var note = "Automated penalty billing for unreturned advance replacement " + replacement.ReplacementNumber;
        var due = today.AddDays(InvoiceDueDays);

        await issuer.EnsureRateAsync(replacement.Currency, today, cancellationToken).ConfigureAwait(false);
        var invoice = await issuer.IssueAsync(
            contact.Id,
            InvoiceTypes.Standard,
            today,
            replacement.Currency,
            created =>
            {
                created.SetDueDate(due);
                created.SetNotes(note);
                created.SetLocale(contact.DocumentLanguage);
            },
            [new InvoiceLineDraft(description, replacement.Quantity, unitPrice, product?.TaxRate ?? FallbackTaxRate) { ProductId = replacement.ReplacementProductId }],
            cancellationToken).ConfigureAwait(false);

        replacement.BillOverdue(clock.UtcNow, invoice.Id, invoice.InvoiceNumber);
        replacements.Update(replacement);
        await events.RecordAsync(
            CreateAdvanceReplacementCommandHandler.EventType,
            replacement.Id,
            "advance_replacement_overdue_billed",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["penalty_invoice_id"] = invoice.Id, ["penalty_amount"] = replacement.PenaltyAmount },
            cancellationToken).ConfigureAwait(false);
    }
}
