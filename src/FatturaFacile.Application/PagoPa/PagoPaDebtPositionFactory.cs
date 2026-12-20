// <copyright file="PagoPaDebtPositionFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Builds a debt position, with the numbers of its payment notices and the split of its payments.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The customers.</param>
/// <param name="positions">The debt positions.</param>
/// <param name="installments">The installments.</param>
/// <param name="allocator">The allocator of the payment identifiers.</param>
public sealed class PagoPaDebtPositionFactory(
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    IRepository<PagoPaDebtPosition> positions,
    IRepository<PagoPaInstallment> installments,
    PagoPaIuvAllocator allocator)
{
    private const string Euro = "EUR";
    private const int CausaleMax = 140;
    private const decimal CentsPerUnit = 100m;

    /// <summary>Stages a debt position, and the installments of its plan; the caller saves.</summary>
    /// <param name="config">The configuration of the creditor.</param>
    /// <param name="draft">What the position is made from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new debt position.</returns>
    public Task<PagoPaDebtPosition> CreateAsync(PagoPaIntermediaryConfig config, PagoPaDebtPositionDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(draft);
        return CreateCoreAsync(config, draft, cancellationToken);
    }

    private static long Outstanding(Invoice invoice)
    {
        var cents = (long)Math.Round((invoice.TotalGross - invoice.TotalPaid) * CentsPerUnit, 0, MidpointRounding.AwayFromZero);
        return cents > 0 ? cents : throw PagoPaErrors.Invalid("amount_cents", "The invoice has nothing left to pay.");
    }

    private static Invoice? InEuro(Invoice? invoice) =>
        invoice is null || string.Equals(invoice.Currency, Euro, StringComparison.Ordinal)
            ? invoice
            : throw PagoPaErrors.NotEuro(invoice.Currency.ToUpper(CultureInfo.InvariantCulture));

    private static string? CausaleOf(PagoPaDebtPositionDraft draft, Invoice? invoice)
    {
        var text = draft.Causale ?? (invoice is null ? null : "Invoice " + invoice.InvoiceNumber);
        return text is { Length: > CausaleMax } ? text[..CausaleMax] : text;
    }

    private async Task<PagoPaDebtPosition> CreateCoreAsync(PagoPaIntermediaryConfig config, PagoPaDebtPositionDraft draft, CancellationToken cancellationToken)
    {
        var invoice = await RequireInvoiceAsync(draft.InvoiceId, cancellationToken).ConfigureAwait(false);
        var contact = await RequireCustomerAsync(draft.CustomerId, invoice, cancellationToken).ConfigureAwait(false);
        var name = draft.DebtorFullName ?? (contact is null ? string.Empty : EbillInvoiceData.DisplayName(contact));
        if (string.IsNullOrWhiteSpace(name))
        {
            throw PagoPaErrors.Invalid("debtor_full_name", "The debtor full name field is required.");
        }

        var amount = draft.AmountCents ?? (invoice is null ? throw PagoPaErrors.Invalid("amount_cents", "The amount cents field is required.") : Outstanding(invoice));
        var due = draft.DueDate ?? invoice?.DueDate ?? invoice?.Date ?? throw PagoPaErrors.Invalid("due_date", "The due date field is required.");
        if (draft.ValidityDate < due)
        {
            throw PagoPaErrors.Invalid("validity_date", "The validity date field must be a date after or equal to due date.");
        }

        if (draft.Installments.Count > 0 && draft.Installments.Sum(i => i.AmountCents) != amount)
        {
            throw PagoPaErrors.Invalid("installments", "The installments must add up to the amount.");
        }

        var rules = draft.Splits.Count > 0 ? draft.Splits : PagoPaSplitJson.Rules(config.SplitRules);
        var shares = PagoPaSplits.Shares(rules, amount);
        var (iuv, notice) = await allocator.NextAsync(config, cancellationToken).ConfigureAwait(false);
        var position = new PagoPaDebtPosition
        {
            ConfigId = config.Id,
            CompanyId = config.CompanyId,
            CustomerId = contact?.Id,
            InvoiceId = invoice?.Id,
            Iuv = iuv,
            NoticeNumber = notice,
            CbillCode = config.CbillCode,
            Causale = CausaleOf(draft, invoice),
            DebtorFiscalCode = draft.DebtorFiscalCode ?? contact?.FiscalCode ?? contact?.VatNumber,
            DebtorFullName = name,
            AmountCents = amount,
            Currency = Euro,
            DueDate = due,
            ValidityDate = draft.ValidityDate,
            IsInstallmentPlan = draft.Installments.Count > 0,
            MultiBeneficiarySplits = PagoPaSplitJson.Write(rules),
        };
        await positions.AddAsync(position, cancellationToken).ConfigureAwait(false);
        await AddInstallmentsAsync(config, position, draft.Installments, (rules, shares), cancellationToken).ConfigureAwait(false);
        return position;
    }

    private async Task AddInstallmentsAsync(
        PagoPaIntermediaryConfig config,
        PagoPaDebtPosition position,
        IReadOnlyList<PagoPaInstallmentDraft> plan,
        (IReadOnlyList<PagoPaSplitRule> Rules, IReadOnlyList<long> Shares) split,
        CancellationToken cancellationToken)
    {
        for (var index = 0; index < plan.Count; index++)
        {
            var (iuv, notice) = await allocator.NextAsync(config, cancellationToken).ConfigureAwait(false);
            var lines = PagoPaSplits.Lines(split.Rules, split.Shares, config.DefaultIban, plan[index].AmountCents, position.AmountCents);
            await installments.AddAsync(
                new PagoPaInstallment
                {
                    DebtPositionId = position.Id,
                    InstallmentNumber = index + 1,
                    Iuv = iuv,
                    NoticeNumber = notice,
                    AmountCents = plan[index].AmountCents,
                    DueDate = plan[index].DueDate,
                    TransferBreakdown = PagoPaSplitJson.Write(lines),
                },
                cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<Invoice?> RequireInvoiceAsync(Guid? invoiceId, CancellationToken cancellationToken)
    {
        var invoice = invoiceId is { } id ? await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return invoiceId is not null && invoice is not { IsDeleted: false }
            ? throw PagoPaErrors.InvalidInvoice()
            : InEuro(invoice);
    }

    private async Task<Contact?> RequireCustomerAsync(Guid? customerId, Invoice? invoice, CancellationToken cancellationToken)
    {
        var id = customerId ?? invoice?.ContactId;
        if (id is not { } contactId)
        {
            return null;
        }

        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false);
        return contact is { IsDeleted: false } ? contact : throw PagoPaErrors.InvalidCustomer();
    }
}
