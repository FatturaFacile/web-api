// <copyright file="AdvanceCreditNoter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A credit note (TD04 in Italy, Gutschrift in Switzerland) against an advance invoice, partial or total: by amount, by VAT line or for
/// everything still open (Laravel "AdvanceCreditNoteService"). The credit note references the advance and reverses its posting, the
/// analytical ledger of the chain takes the credited amounts back per VAT rate and the residual of the order opens again, so a
/// replacement advance or a larger final settlement can be issued.
/// </summary>
/// <param name="notes">The credit and debit note engine.</param>
/// <param name="ledger">The analytical ledger of the chain.</param>
/// <param name="links">The links.</param>
/// <param name="vatLines">The VAT lines of the links.</param>
/// <param name="installments">The installments.</param>
public sealed class AdvanceCreditNoter(
    CorrectiveNoteIssuer notes,
    ChainLedger ledger,
    IRepository<DownPaymentLink> links,
    IRepository<DownPaymentLinkVatLine> vatLines,
    IRepository<DownPaymentInstallment> installments)
{
    /// <summary>Gets what a credit note would take back and what the order would hold open afterwards.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="link">The advance invoice.</param>
    /// <param name="request">The credit note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The advance cannot be credited or the credit exceeds what is open of it.</exception>
    public Task<CreditNotePreviewDto> PreviewAsync(DownPaymentChain chain, DownPaymentLink link, CreditNoteRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(link);
        ArgumentNullException.ThrowIfNull(request);
        return PreviewCoreAsync(chain, link, request, cancellationToken);
    }

    /// <summary>Issues the credit note and reopens the chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="link">The advance invoice.</param>
    /// <param name="request">The credit note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link of the credit note.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The advance cannot be credited or the amount exceeds what is open of it.</exception>
    public Task<DownPaymentLink> IssueAsync(DownPaymentChain chain, DownPaymentLink link, CreditNoteRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(link);
        ArgumentNullException.ThrowIfNull(request);
        return IssueCoreAsync(chain, link, request, cancellationToken);
    }

    private static void AssertCreditable(DownPaymentLink link)
    {
        if (!string.Equals(link.LinkType, LinkTypes.AdvanceInvoiceTd02, StringComparison.Ordinal))
        {
            throw DownPaymentErrors.LinkNotAnAdvance();
        }

        if (link.Status is not (LinkStatuses.Issued or LinkStatuses.PartiallyCredited))
        {
            throw DownPaymentErrors.AdvanceNotCreditable(link.Status);
        }
    }

    private static List<VatSlice> SlicesOf(DownPaymentLink link, IReadOnlyList<DownPaymentLinkVatLine> lines, CreditNoteRequest request)
    {
        var open = lines.Select(l => new VatBase(DocumentTotalsCalculator.Round(l.VatPercentage), l.ResidualNetAmount)).OrderBy(b => b.Rate).ToList();
        var slices = request.Mode switch
        {
            CreditNoteModes.Total => [.. open.Select(b => MultiVatAllocator.Slice(b.Rate, b.Net)).Where(s => s.Net > 0m)],
            CreditNoteModes.Amount => ByAmount(request, open),
            CreditNoteModes.Lines => ByLines(request, open),
            _ => throw DownPaymentErrors.CreditModeInvalid(),
        };
        if (slices.Count == 0)
        {
            throw DownPaymentErrors.CreditNothingOpen();
        }

        foreach (var slice in slices)
        {
            if (slice.Net > open.Where(b => b.Rate == slice.VatRate).Sum(b => b.Net))
            {
                throw DownPaymentErrors.CreditExceedsAdvance(link.ResidualGross());
            }
        }

        return slices;
    }

    private static List<VatSlice> ByAmount(CreditNoteRequest request, List<VatBase> open)
    {
        var amount = DocumentTotalsCalculator.Round(request.Amount ?? 0m);
        if (amount <= 0m)
        {
            throw DownPaymentErrors.CreditAmountInvalid();
        }

        var positive = open.Where(b => b.Net > 0m).ToList();
        return positive.Count == 0 ? throw DownPaymentErrors.CreditNothingOpen() : [.. MultiVatAllocator.AllocateGross(amount, positive)];
    }

    private static List<VatSlice> ByLines(CreditNoteRequest request, List<VatBase> open)
    {
        var nets = new SortedDictionary<decimal, decimal>();
        foreach (var line in request.Lines ?? [])
        {
            var rate = DocumentTotalsCalculator.Round(line.VatRate);
            var net = DocumentTotalsCalculator.Round(line.Net);
            if (!open.Exists(b => b.Rate == rate) || net <= 0m)
            {
                throw DownPaymentErrors.CreditLineInvalid(rate);
            }

            nets[rate] = nets.GetValueOrDefault(rate) + net;
        }

        return [.. nets.Select(pair => MultiVatAllocator.Slice(pair.Key, pair.Value))];
    }

    private async Task<CreditNotePreviewDto> PreviewCoreAsync(DownPaymentChain chain, DownPaymentLink link, CreditNoteRequest request, CancellationToken cancellationToken)
    {
        AssertCreditable(link);
        var lines = await vatLines.ListAsync(v => v.LinkId == link.Id, cancellationToken).ConfigureAwait(false);
        var slices = SlicesOf(link, lines, request);
        var gross = DocumentTotalsCalculator.Round(slices.Sum(s => s.Gross));
        return new CreditNotePreviewDto(
            slices,
            DocumentTotalsCalculator.Round(slices.Sum(s => s.Net)),
            DocumentTotalsCalculator.Round(slices.Sum(s => s.Vat)),
            gross,
            chain.ResidualOrderGross,
            DocumentTotalsCalculator.Round(chain.ResidualOrderGross + gross),
            DocumentTotalsCalculator.Round(link.ResidualGross() - gross));
    }

    private async Task<DownPaymentLink> IssueCoreAsync(DownPaymentChain chain, DownPaymentLink link, CreditNoteRequest request, CancellationToken cancellationToken)
    {
        AssertCreditable(link);
        var lines = await vatLines.ListAsync(v => v.LinkId == link.Id, cancellationToken).ConfigureAwait(false);
        var slices = SlicesOf(link, lines, request);
        var text = $"Credit note on advance invoice {link.DocumentNumber}";
        IReadOnlyList<InvoiceLineInput> items = [.. slices.Select(s => new InvoiceLineInput(ProductId: null, text, 1m, s.Net, s.VatRate, 0m))];
        var creditNote = await notes.IssueAsync(
            new CorrectiveNoteRequest(link.DocumentId!.Value, CorrectiveNoteKind.Credit, request.Date, DueDate: null, $"{text}. {request.Reason}".TrimEnd(), items),
            cancellationToken).ConfigureAwait(false);

        var credit = new DownPaymentLink(chain.Id, chain.SourceType, chain.SourceId, LinkTypes.CreditNoteTd04, LinkStatuses.Issued);
        credit.SetDocument(creditNote.Id, creditNote.InvoiceNumber, creditNote.Date);
        credit.SetOrigin(link.InstallmentId, link.Id);
        credit.SetAmounts(slices.Sum(s => s.Net), slices.Sum(s => s.Vat), slices.Sum(s => s.Gross));
        await links.AddAsync(credit, cancellationToken).ConfigureAwait(false);
        foreach (var slice in slices)
        {
            await vatLines.AddAsync(new DownPaymentLinkVatLine(credit.Id, AdvanceEmitter.VatCode(chain, slice.VatRate), slice.VatRate, slice.Net, slice.Vat, slice.Gross), cancellationToken).ConfigureAwait(false);
            if (lines.FirstOrDefault(l => l.VatPercentage == slice.VatRate) is { } line)
            {
                line.AddCredited(slice.Net, slice.Vat, slice.Gross);
                vatLines.Update(line);
            }
        }

        link.AddCredited(slices.Sum(s => s.Gross));
        var open = lines.Sum(l => l.ResidualGrossAmount);
        var settledStatus = link.SettledGrossAmount > 0m ? LinkStatuses.Settled : LinkStatuses.Credited;
        link.ChangeStatus(open > 0m ? LinkStatuses.PartiallyCredited : settledStatus);
        if (link.InstallmentId is { } installmentId
            && string.Equals(link.Status, LinkStatuses.Credited, StringComparison.Ordinal)
            && await installments.GetByIdAsync(installmentId, cancellationToken).ConfigureAwait(false) is { } installment)
        {
            installment.Reopen();
        }

        _ = await ledger.RefreshAsync(chain, cancellationToken).ConfigureAwait(false);
        return credit;
    }
}
