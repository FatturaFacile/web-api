// <copyright file="AdvanceEmitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Issues the VAT-bearing documents of a chain (Laravel "AdvanceEmissionService"): the advance invoice (TD02 in Italy, Akontorechnung in
/// Switzerland) and the pro-forma advance request, which posts nothing until the customer pays and is then converted into the advance
/// invoice dated on the payment day (Art. 6 par. 4 DPR 633/72, Art. 40 LIVA). Every document goes through the sales invoice engine, so
/// numbering, VAT, the ledger posting are those of any other invoice; the per-VAT-rate ledger of the chain follows.
/// </summary>
/// <param name="issuer">The invoice engine.</param>
/// <param name="ledger">The analytical ledger of the chain.</param>
/// <param name="links">The links.</param>
/// <param name="vatLines">The VAT lines of the links.</param>
/// <param name="installments">The installments.</param>
/// <param name="sender">The mediator, for the collection of a converted request.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AdvanceEmitter(
    InvoiceIssuer issuer,
    ChainLedger ledger,
    IRepository<DownPaymentLink> links,
    IRepository<DownPaymentLinkVatLine> vatLines,
    IRepository<DownPaymentInstallment> installments,
    ISender sender,
    IUnitOfWork unitOfWork)
{
    /// <summary>Splits an installment over the VAT rates still open of the chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="installment">The installment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The slices.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The installment no longer fits in what is left of the source.</exception>
    public Task<IReadOnlyList<VatSlice>> SlicesForAsync(DownPaymentChain chain, DownPaymentInstallment installment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(installment);
        return SlicesForCoreAsync(chain, installment, cancellationToken);
    }

    /// <summary>Issues the advance invoice of a set of VAT slices and records it in the chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="installment">The installment, or <see langword="null"/> for an imputed deposit.</param>
    /// <param name="slices">The slices.</param>
    /// <param name="options">The header of the invoice.</param>
    /// <param name="proforma">The pro-forma request the invoice converts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link of the advance.</returns>
    public Task<DownPaymentLink> IssueAdvanceAsync(DownPaymentChain chain, DownPaymentInstallment? installment, IReadOnlyList<VatSlice> slices, AdvanceOptions options, DownPaymentLink? proforma, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(slices);
        return IssueAdvanceCoreAsync(chain, installment, slices, options, proforma, cancellationToken);
    }

    /// <summary>
    /// Issues the pro-forma advance request of a set of VAT slices: no VAT and no revenue are posted, it only reserves what it asks for and
    /// opens a receivable expectation until the payment comes.
    /// </summary>
    /// <param name="chain">The chain.</param>
    /// <param name="installment">The installment.</param>
    /// <param name="slices">The slices.</param>
    /// <param name="options">The header of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link of the request.</returns>
    public Task<DownPaymentLink> RequestProformaAsync(DownPaymentChain chain, DownPaymentInstallment installment, IReadOnlyList<VatSlice> slices, AdvanceOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(installment);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(slices);
        return RequestProformaCoreAsync(chain, installment, slices, options, cancellationToken);
    }

    /// <summary>
    /// Converts the open pro-forma request into the official advance invoice dated on the payment day and records the collection against
    /// it. Safe to call twice: a request already converted returns the invoice it produced.
    /// </summary>
    /// <param name="chain">The chain.</param>
    /// <param name="link">The pro-forma request.</param>
    /// <param name="payment">The collection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link of the advance invoice.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The link is not an open pro-forma request.</exception>
    public Task<DownPaymentLink> ConvertProformaAsync(DownPaymentChain chain, DownPaymentLink link, ProformaCollection payment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(link);
        ArgumentNullException.ThrowIfNull(payment);
        return ConvertProformaCoreAsync(chain, link, payment, cancellationToken);
    }

    /// <summary>Gets the VAT code a line of a chain carries ("IVA 22%" or "MWST 8.1%").</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="rate">The VAT rate.</param>
    /// <returns>The code.</returns>
    internal static string VatCode(DownPaymentChain chain, decimal rate) =>
        (string.Equals(chain.Jurisdiction, DownPaymentChain.JurisdictionSwitzerland, StringComparison.Ordinal) ? "MWST " : "IVA ") + rate.ToString("0.##", CultureInfo.InvariantCulture) + "%";

    private static string Describe(DownPaymentChain chain, string? label) =>
        $"Advance invoice - {(string.IsNullOrEmpty(label) ? chain.ChainNumber : label)} ({chain.SourceNumber})";

    private async Task<Invoice> IssueDocumentAsync(DownPaymentChain chain, DownPaymentInstallment? installment, IReadOnlyList<VatSlice> slices, AdvanceOptions options, Guid? proformaId, bool proforma, CancellationToken cancellationToken)
    {
        var overrides = new BillingOverrides
        {
            Date = new Optional<DateOnly?>(options.Date),
            DueDate = new Optional<DateOnly?>(options.DueDate),
        };
        var (date, due) = await issuer.HeaderDatesAsync(overrides, cancellationToken).ConfigureAwait(false);
        await issuer.EnsureRateAsync(chain.Currency, date, cancellationToken).ConfigureAwait(false);
        var description = Describe(chain, options.Label ?? installment?.MilestoneLabel);
        IReadOnlyList<InvoiceLineDraft> drafts = [.. slices.Select(slice => new InvoiceLineDraft(description, 1m, slice.Net, slice.VatRate))];
        var quoteId = string.Equals(chain.SourceType, SourceTypes.Quote, StringComparison.Ordinal) ? chain.SourceId : (Guid?)null;
        return await issuer.IssueAsync(
            chain.CustomerId,
            proforma ? InvoiceTypes.Proforma : InvoiceTypes.Standard,
            date,
            chain.Currency,
            created =>
            {
                overrides.Apply(created, due, "Down payment chain " + chain.ChainNumber);
                created.SetSources(quoteId, chain.SalesOrderId, deliveryNoteId: null, proformaId, relatedInvoiceId: null);
                created.SetFiscalFlags(chain.Jurisdiction, splitPayment: false, reverseCharge: false);
                created.MarkDeposit();
            },
            drafts,
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<DownPaymentLink> RecordLinkAsync(DownPaymentChain chain, DownPaymentInstallment? installment, (string Type, string Status) kind, Invoice document, IReadOnlyList<VatSlice> slices, DownPaymentLink? parent, CancellationToken cancellationToken)
    {
        var net = slices.Sum(s => s.Net);
        var vat = slices.Sum(s => s.Vat);
        var link = new DownPaymentLink(chain.Id, chain.SourceType, chain.SourceId, kind.Type, kind.Status);
        link.SetDocument(document.Id, document.InvoiceNumber, document.Date);
        link.SetOrigin(installment?.Id, parent?.Id);
        link.SetAmounts(net, vat, net + vat);
        await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        foreach (var slice in slices)
        {
            await vatLines.AddAsync(new DownPaymentLinkVatLine(link.Id, VatCode(chain, slice.VatRate), slice.VatRate, slice.Net, slice.Vat, slice.Gross), cancellationToken).ConfigureAwait(false);
        }

        return link;
    }

    private async Task<IReadOnlyList<VatSlice>> SlicesForCoreAsync(DownPaymentChain chain, DownPaymentInstallment installment, CancellationToken cancellationToken)
    {
        var open = await ledger.ResidualBasesAsync(chain, cancellationToken).ConfigureAwait(false);
        decimal? amount = installment.CalculationMode switch
        {
            CalculationModes.FixedNet => installment.AmountNet,
            CalculationModes.FixedGross => installment.AmountGross,
            _ => null,
        };
        return InstallmentPlanner.ComputeAdvance(installment.CalculationMode, installment.Percentage, amount, chain.TotalContractNet, open, installment.Sequence).VatBreakdown;
    }

    private async Task<DownPaymentLink> IssueAdvanceCoreAsync(DownPaymentChain chain, DownPaymentInstallment? installment, IReadOnlyList<VatSlice> slices, AdvanceOptions options, DownPaymentLink? proforma, CancellationToken cancellationToken)
    {
        var invoice = await IssueDocumentAsync(chain, installment, slices, options, proformaId: proforma?.DocumentId, proforma: false, cancellationToken).ConfigureAwait(false);
        var link = await RecordLinkAsync(chain, installment, (LinkTypes.AdvanceInvoiceTd02, LinkStatuses.Issued), invoice, slices, proforma, cancellationToken).ConfigureAwait(false);
        installment?.Link(InstallmentStatuses.Invoiced, documentId: null, invoice.Id);
        _ = await ledger.RefreshAsync(chain, cancellationToken).ConfigureAwait(false);
        return link;
    }

    private async Task<DownPaymentLink> RequestProformaCoreAsync(DownPaymentChain chain, DownPaymentInstallment installment, IReadOnlyList<VatSlice> slices, AdvanceOptions options, CancellationToken cancellationToken)
    {
        var invoice = await IssueDocumentAsync(chain, installment, slices, options, proformaId: null, proforma: true, cancellationToken).ConfigureAwait(false);
        var link = await RecordLinkAsync(chain, installment, (LinkTypes.ProformaAdvanceRequest, LinkStatuses.Open), invoice, slices, parent: null, cancellationToken).ConfigureAwait(false);
        installment.Link(InstallmentStatuses.Requested, invoice.Id, invoiceId: null);
        _ = await ledger.RefreshAsync(chain, cancellationToken).ConfigureAwait(false);
        return link;
    }

    private async Task<DownPaymentLink> ConvertProformaCoreAsync(DownPaymentChain chain, DownPaymentLink link, ProformaCollection payment, CancellationToken cancellationToken)
    {
        if (!string.Equals(link.LinkType, LinkTypes.ProformaAdvanceRequest, StringComparison.Ordinal))
        {
            throw DownPaymentErrors.LinkNotAProforma();
        }

        if (string.Equals(link.Status, LinkStatuses.Converted, StringComparison.Ordinal))
        {
            return (await links.ListAsync(l => l.ParentLinkId == link.Id && l.LinkType == LinkTypes.AdvanceInvoiceTd02, cancellationToken).ConfigureAwait(false))[0];
        }

        if (!string.Equals(link.Status, LinkStatuses.Open, StringComparison.Ordinal))
        {
            throw DownPaymentErrors.ProformaNotOpen();
        }

        var lines = await vatLines.ListAsync(v => v.LinkId == link.Id, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<VatSlice> slices = [.. lines.OrderBy(l => l.VatPercentage).Select(l => new VatSlice(l.VatPercentage, l.NetAmount, l.VatAmount, l.GrossAmount))];
        var installment = link.InstallmentId is { } installmentId
            ? await installments.GetByIdAsync(installmentId, cancellationToken).ConfigureAwait(false)
            : null;

        // The request stops reserving the amount in the same moment the invoice takes it over.
        link.ChangeStatus(LinkStatuses.Converted);
        var advance = await IssueAdvanceAsync(chain, installment, slices, new AdvanceOptions(payment.PaidAt, payment.PaidAt, installment?.MilestoneLabel), link, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await sender.Send(
            new RecordInvoicePaymentCommand(advance.DocumentId!.Value)
            {
                Amount = new Optional<decimal?>(advance.GrossAmount),
                PaidAt = new Optional<DateOnly?>(payment.PaidAt),
                PaymentMethod = new Optional<string?>(payment.PaymentMethod),
                Reference = new Optional<string?>(payment.Reference ?? ("DPC-" + link.Id.ToString("D", CultureInfo.InvariantCulture))),
                Notes = new Optional<string?>("Down payment " + chain.ChainNumber),
            },
            cancellationToken).ConfigureAwait(false);
        installment?.ChangeStatus(InstallmentStatuses.Converted);
        await ledger.FlushAsync(cancellationToken).ConfigureAwait(false);
        return advance;
    }
}
