// <copyright file="RunInvoicing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>
/// The invoices of an approved run: the sales invoice of the provider and, through the intercompany engine, the supplier
/// invoice of each recipient. A true-down is a credit note on the latest invoice of the year. It runs inside the transaction
/// of the caller, so a failure for one recipient leaves nothing behind.
/// </summary>
/// <param name="repositories">The records.</param>
/// <param name="parties">The intercompany party links.</param>
/// <param name="documents">The sales document issuers.</param>
/// <param name="mirror">The intercompany mirroring.</param>
/// <param name="texts">The invoice wording.</param>
/// <param name="accounting">The accounting currency.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunInvoicing(
    RunInvoicingRepositories repositories,
    RunParties parties,
    RunDocumentIssuers documents,
    IntercompanyMirrorService mirror,
    RunTexts texts,
    AccountingCurrency accounting,
    IUnitOfWork unitOfWork)
{
    private const int DueDays = 30;

    private const string NotSubjectNature = "N2.1";

    /// <summary>Issues the invoices of every recipient of a run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="dossier">The reference of the benefit test dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the invoices are stored.</returns>
    public Task IssueAsync(TransferPricingRun run, string dossier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return IssueCoreAsync(run, dossier, cancellationToken);
    }

    private static string Jurisdiction(TransferPricingAgreement agreement, string currency)
    {
        var swiss = agreement.JurisdictionAxis switch
        {
            "CH_IT" => true,
            "IT_CH" => false,
            _ => string.Equals(currency, "CHF", StringComparison.Ordinal),
        };
        return swiss ? Invoice.JurisdictionSwitzerland : Invoice.JurisdictionItaly;
    }

    private static void Configure(Invoice invoice, TransferPricingRun run, TransferPricingAgreement agreement, string reference, string accountingCurrency)
    {
        invoice.SetFiscalFlags(Jurisdiction(agreement, run.Currency), splitPayment: false, reverseCharge: false);
        invoice.SetDueDate(run.PeriodEnd.AddDays(DueDays));
        invoice.SetNotes(reference);

        // Italian provider, Swiss recipient: services outside the Italian VAT scope (art. 7-ter DPR 633/72).
        if (string.Equals(agreement.JurisdictionAxis, "IT_CH", StringComparison.Ordinal) && agreement.VatRate == 0m)
        {
            invoice.SetVatNature(NotSubjectNature);
        }

        // The run rate converts the books to the run currency; a document states the opposite direction.
        if (run.ExchangeRate != 1m && !string.Equals(run.Currency, accountingCurrency, StringComparison.OrdinalIgnoreCase))
        {
            invoice.SetExchangeRate(Math.Round(1m / run.ExchangeRate, 6, MidpointRounding.AwayFromZero), InvoiceExchangeRateSources.Document);
        }
    }

    private async Task IssueCoreAsync(TransferPricingRun run, string dossier, CancellationToken cancellationToken)
    {
        // Every recipient is checked before the first document is written.
        foreach (var charge in await ChargesAsync(run, cancellationToken).ConfigureAwait(false))
        {
            if (charge.Figures.Recharge < 0m)
            {
                await CreditLatestAsync(run, charge, dossier, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                await InvoiceAsync(run, charge, dossier, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task<IReadOnlyList<RunCharge>> ChargesAsync(TransferPricingRun run, CancellationToken cancellationToken)
    {
        var runId = run.Id;
        Guid[] ids = [.. run.AgreementIds ?? []];
        var rows = await repositories.Lines.ListAsync(l => l.RunId == runId, cancellationToken).ConfigureAwait(false);
        var scope = await repositories.Agreements.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var charges = new List<RunCharge>();
        foreach (var agreement in scope.OrderBy(a => a.ContractCode, StringComparer.Ordinal))
        {
            var figures = RunFigures.Of(rows.Where(l => l.AgreementId == agreement.Id));
            if (figures.Recharge != 0m)
            {
                var party = await parties.RequireAsync(agreement, cancellationToken).ConfigureAwait(false);
                charges.Add(new RunCharge(agreement, figures, party));
            }
        }

        return charges;
    }

    private async Task InvoiceAsync(TransferPricingRun run, RunCharge charge, string dossier, CancellationToken cancellationToken)
    {
        var agreement = charge.Agreement;
        var reference = await texts.ReferenceAsync(run.RunCode, agreement.ContractCode, dossier, cancellationToken).ConfigureAwait(false);
        var items = await texts.ItemsAsync(agreement, charge.Figures, cancellationToken).ConfigureAwait(false);
        var own = await accounting.CodeAsync(cancellationToken).ConfigureAwait(false);
        InvoiceLineDraft[] drafts = [.. items.Select(i => new InvoiceLineDraft(i.Description, 1m, decimal.Parse(i.Amount, CultureInfo.InvariantCulture), agreement.VatRate))];
        var invoice = await documents.Invoices.IssueAsync(
            agreement.RecipientContactId!.Value,
            InvoiceTypes.Standard,
            run.PeriodEnd,
            run.Currency,
            created => Configure(created, run, agreement, reference, own),
            drafts,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var link = await MirrorAsync(charge, invoice, cancellationToken).ConfigureAwait(false);
        await StoreAsync(run, charge, invoice, link, creditNoteId: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task CreditLatestAsync(TransferPricingRun run, RunCharge charge, string dossier, CancellationToken cancellationToken)
    {
        var agreement = charge.Agreement;
        var original = await LatestInvoiceAsync(run, agreement, cancellationToken).ConfigureAwait(false);
        var description = await texts.TrueDownAsync(agreement.ContractCode, run.FiscalYear, cancellationToken).ConfigureAwait(false);
        var reference = await texts.ReferenceAsync(run.RunCode, agreement.ContractCode, dossier, cancellationToken).ConfigureAwait(false);
        var item = new InvoiceLineInput(ProductId: null, description, 1m, -charge.Figures.Recharge, agreement.VatRate, DiscountPercentage: null);
        var note = await documents.Notes.IssueAsync(
            new CorrectiveNoteRequest(original.Id, CorrectiveNoteKind.Credit, Date: null, DueDate: null, reference, [item], original.VatNature),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var link = await MirrorAsync(charge, note, cancellationToken).ConfigureAwait(false);
        await StoreAsync(run, charge, original, link, note.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Invoice> LatestInvoiceAsync(TransferPricingRun run, TransferPricingAgreement agreement, CancellationToken cancellationToken)
    {
        var (year, agreementId) = (run.FiscalYear, agreement.Id);
        var periodic = (await repositories.Runs.ListAsync(
            r => r.FiscalYear == year && r.RunType == TransferPricingRunVocabulary.Regular && r.Status == TransferPricingRunVocabulary.Invoiced,
            cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToHashSet();
        var previous = (await repositories.RunInvoices.ListAsync(
            i => i.AgreementId == agreementId && i.Status == TransferPricingRunVocabulary.InvoiceIssued, cancellationToken).ConfigureAwait(false))
            .Where(i => periodic.Contains(i.RunId))
            .OrderByDescending(i => i.CreatedAt).ThenByDescending(i => i.Id)
            .FirstOrDefault();
        var invoice = previous?.ActiveInvoiceId is { } id ? await repositories.Invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return invoice ?? throw TransferPricingErrors.NoInvoiceToCredit(agreement.ContractCode);
    }

    private Task<IntercompanyTransactionLink> MirrorAsync(RunCharge charge, Invoice document, CancellationToken cancellationToken) =>
        parties.InGroupAsync(
            charge.Party,
            async group =>
            {
                var link = await mirror.MirrorIssuedAsync(group, charge.Party, document, cancellationToken).ConfigureAwait(false);
                if (string.Equals(link.Status, IntercompanyVocabulary.Drafted, StringComparison.Ordinal))
                {
                    await mirror.ConfirmAsync(link, cancellationToken).ConfigureAwait(false);
                }

                return string.Equals(link.Status, IntercompanyVocabulary.Failed, StringComparison.Ordinal)
                    ? throw TransferPricingErrors.MirrorFailed(charge.Agreement.ContractCode)
                    : link;
            },
            cancellationToken);

    private async Task StoreAsync(TransferPricingRun run, RunCharge charge, Invoice active, IntercompanyTransactionLink link, Guid? creditNoteId, CancellationToken cancellationToken)
    {
        await repositories.RunInvoices.AddAsync(
            new TransferPricingRunInvoice
            {
                RunId = run.Id,
                AgreementId = charge.Agreement.Id,
                RecipientTenantId = charge.Agreement.RecipientTenantId,
                ActiveInvoiceId = active.Id,
                ActiveInvoiceNumber = active.InvoiceNumber,
                PassiveInvoiceId = link.MirrorDocumentId,
                TransactionLinkId = link.Id,
                CreditNoteId = creditNoteId,
                Status = creditNoteId is null ? TransferPricingRunVocabulary.InvoiceIssued : TransferPricingRunVocabulary.InvoiceCredited,
                NetAmount = charge.Figures.Recharge,
                Currency = run.Currency,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
