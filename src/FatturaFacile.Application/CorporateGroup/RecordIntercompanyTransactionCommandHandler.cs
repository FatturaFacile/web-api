// <copyright file="RecordIntercompanyTransactionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>
/// Handles <see cref="RecordIntercompanyTransactionCommand"/>: the seller gets a sales order, a sales invoice and its journal entry,
/// the buyer the mirrored purchase documents and entry. The user needs the permission on both companies.
/// </summary>
/// <param name="access">The access rules.</param>
/// <param name="companies">The companies.</param>
/// <param name="settings">The accounting settings.</param>
/// <param name="transactions">The operations.</param>
/// <param name="documents">The documents.</param>
/// <param name="numbering">The document numbering.</param>
/// <param name="ledger">The postings.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the booking.")]
public sealed class RecordIntercompanyTransactionCommandHandler(
    CorporateAccess access,
    IRepository<Company> companies,
    IRepository<CompanyAccountingSetting> settings,
    IRepository<CorporateIntercompanyTransaction> transactions,
    IRepository<CorporateIntercompanyDocument> documents,
    CompanyDocumentNumbering numbering,
    CorporateIntercompanyLedger ledger,
    IntercompanyPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordIntercompanyTransactionCommand, IntercompanyTransactionDetailDto>
{
    /// <inheritdoc/>
    public Task<IntercompanyTransactionDetailDto> Handle(RecordIntercompanyTransactionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Guid Required(Guid? account, Company company, string field) =>
        account ?? throw CorporateGroupErrors.AccountMissing(company.Code, field);

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string currency, string description) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = currency, Description = description };

    private async Task<IntercompanyTransactionDetailDto> HandleCoreAsync(RecordIntercompanyTransactionCommand request, CancellationToken cancellationToken)
    {
        var sellerId = request.SellerCompanyId!.Value;
        var buyerId = request.BuyerCompanyId!.Value;
        var actor = await access.ResolveAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(CompanyPermissions.IntercompanyManage, sellerId);
        actor.Require(CompanyPermissions.IntercompanyManage, buyerId);
        var seller = await companies.GetByIdAsync(sellerId, cancellationToken).ConfigureAwait(false) ?? throw CorporateGroupErrors.CompanyNotFound();
        var buyer = await companies.GetByIdAsync(buyerId, cancellationToken).ConfigureAwait(false) ?? throw CorporateGroupErrors.CompanyNotFound();
        if (!seller.IsActive || !buyer.IsActive)
        {
            throw CorporateGroupErrors.CompanyInactive();
        }

        var currency = (request.Currency ?? seller.Currency).ToUpperInvariant();
        if (!string.Equals(seller.Currency, currency, StringComparison.Ordinal) || !string.Equals(buyer.Currency, currency, StringComparison.Ordinal))
        {
            throw CorporateGroupErrors.CurrencyMismatch();
        }

        var net = JournalAmounts.Ledger(request.NetAmount!.Value);
        var tax = JournalAmounts.Ledger(request.TaxAmount ?? 0m);
        var gross = net + tax;
        var date = request.TransactionDate!.Value;
        var type = request.TransactionType ?? CorporateIntercompanyVocabulary.Goods;
        var description = string.IsNullOrWhiteSpace(request.Description) ? "Intercompany " + type : request.Description;

        var sellerAccounts = await SettingsAsync(sellerId, cancellationToken).ConfigureAwait(false);
        var receivable = Required(sellerAccounts.IcReceivableAccountId, seller, "ic_receivable_account_id");
        var revenue = Required(sellerAccounts.IcRevenueAccountId, seller, "ic_revenue_account_id");
        var outputVat = tax > 0m ? Required(sellerAccounts.VatPayableAccountId, seller, "vat_payable_account_id") : Guid.Empty;
        var buyerAccounts = await SettingsAsync(buyerId, cancellationToken).ConfigureAwait(false);
        var payable = Required(buyerAccounts.IcPayableAccountId, buyer, "ic_payable_account_id");
        var expense = Required(buyerAccounts.IcExpenseAccountId, buyer, "ic_expense_account_id");
        var inputVat = tax > 0m ? Required(buyerAccounts.VatReceivableAccountId, buyer, "vat_receivable_account_id") : Guid.Empty;

        var transaction = new CorporateIntercompanyTransaction
        {
            SellerCompanyId = sellerId,
            BuyerCompanyId = buyerId,
            TransactionType = type,
            TransactionDate = date,
            Currency = currency,
            NetAmount = net,
            TaxAmount = tax,
            GrossAmount = gross,
            Description = description,
        };
        var lines = request.Lines is { Count: > 0 } sent ? sent : [new(description, 1m, net)];

        async Task<CorporateIntercompanyDocument> IssueAsync(Company company, Company counterparty, string side, string documentType, string series)
        {
            var document = new CorporateIntercompanyDocument
            {
                TransactionId = transaction.Id,
                CompanyId = company.Id,
                CounterpartyCompanyId = counterparty.Id,
                Side = side,
                DocumentType = documentType,
                SeriesCode = series,
                DocumentNumber = await numbering.NextAsync(company.Id, series, date.Year, cancellationToken).ConfigureAwait(false),
                DocumentDate = date,
                Currency = currency,
                NetAmount = net,
                TaxAmount = tax,
                GrossAmount = gross,
                Lines = lines,
            };
            await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
            return document;
        }

        var salesOrder = await IssueAsync(seller, buyer, CorporateIntercompanyVocabulary.SellerSide, CorporateIntercompanyVocabulary.SalesOrder, CorporateIntercompanyVocabulary.SalesOrderSeries).ConfigureAwait(false);
        var salesInvoice = await IssueAsync(seller, buyer, CorporateIntercompanyVocabulary.SellerSide, CorporateIntercompanyVocabulary.SalesInvoice, CorporateIntercompanyVocabulary.SalesInvoiceSeries).ConfigureAwait(false);
        var purchaseOrder = await IssueAsync(buyer, seller, CorporateIntercompanyVocabulary.BuyerSide, CorporateIntercompanyVocabulary.PurchaseOrder, CorporateIntercompanyVocabulary.PurchaseOrderSeries).ConfigureAwait(false);
        var purchaseInvoice = await IssueAsync(buyer, seller, CorporateIntercompanyVocabulary.BuyerSide, CorporateIntercompanyVocabulary.PurchaseInvoice, CorporateIntercompanyVocabulary.PurchaseInvoiceSeries).ConfigureAwait(false);
        transaction.Reference = string.IsNullOrWhiteSpace(request.Reference) ? salesInvoice.DocumentNumber : request.Reference.Trim();
        await transactions.AddAsync(transaction, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        List<JournalPostingLine> sellerLines =
        [
            Line(receivable, gross, 0m, currency, "Intercompany receivable " + buyer.Code),
            Line(revenue, 0m, net, currency, "Intercompany revenue " + buyer.Code),
        ];
        List<JournalPostingLine> buyerLines = [Line(expense, net, 0m, currency, "Intercompany cost " + seller.Code)];
        if (tax > 0m)
        {
            sellerLines.Add(Line(outputVat, 0m, tax, currency, "Output VAT"));
            buyerLines.Add(Line(inputVat, tax, 0m, currency, "Input VAT"));
        }

        buyerLines.Add(Line(payable, 0m, gross, currency, "Intercompany payable " + seller.Code));
        salesInvoice.JournalEntryId = await ledger.PostAsync(salesInvoice, description, sellerLines, cancellationToken).ConfigureAwait(false);
        purchaseInvoice.JournalEntryId = await ledger.PostAsync(purchaseInvoice, description, buyerLines, cancellationToken).ConfigureAwait(false);
        transaction.SellerJournalEntryId = salesInvoice.JournalEntryId;
        transaction.BuyerJournalEntryId = purchaseInvoice.JournalEntryId;
        documents.Update(salesInvoice);
        documents.Update(purchaseInvoice);
        transactions.Update(transaction);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(transaction, [salesOrder, salesInvoice, purchaseOrder, purchaseInvoice], cancellationToken).ConfigureAwait(false);
    }

    private async Task<CompanyAccountingSetting> SettingsAsync(Guid companyId, CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(s => s.CompanyId == companyId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : new CompanyAccountingSetting { CompanyId = companyId };
    }
}
