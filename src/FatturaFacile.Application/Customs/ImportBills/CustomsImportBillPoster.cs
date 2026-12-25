// <copyright file="CustomsImportBillPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>
/// Writes the journal entry of a bill: the duty debits the duty expense, the import VAT debits the input VAT with base
/// and rate for the VAT return, both credit the customs payable. No account is assumed.
/// </summary>
/// <param name="settings">The customs settings.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenant">The active company.</param>
/// <param name="journals">The way into the journal.</param>
/// <param name="periods">The fiscal periods.</param>
/// <param name="vatAccounts">The VAT accounts.</param>
/// <param name="currency">The accounting currency.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one accounting posting.")]
public sealed class CustomsImportBillPoster(
    IRepository<CustomsSettings> settings,
    IRepository<LedgerAccount> accounts,
    IRepository<Tenant> tenants,
    ITenantProvider tenant,
    JournalPostingService journals,
    FiscalPeriodResolver periods,
    VatAccountResolver vatAccounts,
    AccountingCurrency currency)
{
    /// <summary>The source document type of the journal entries.</summary>
    public const string Source = "customs_import_bill";

    /// <summary>Posts a bill.</summary>
    /// <param name="bill">The bill.</param>
    /// <param name="actor">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry.</returns>
    /// <exception cref="Domain.Exceptions.DomainException">The bill cannot be posted.</exception>
    public Task<Guid> PostAsync(CustomsImportBill bill, Guid? actor, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bill);
        return PostCoreAsync(bill, actor, cancellationToken);
    }

    private async Task<Guid> PostCoreAsync(CustomsImportBill bill, Guid? actor, CancellationToken cancellationToken)
    {
        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(accounting, bill.Currency, StringComparison.OrdinalIgnoreCase))
        {
            throw CustomsErrors.ImportBillNotInAccountingCurrency(bill.Currency, accounting);
        }

        var lines = await LinesAsync(bill, accounting, cancellationToken).ConfigureAwait(false);
        var period = await periods.ForDateAsync(bill.BillDate, cancellationToken).ConfigureAwait(false);
        var written = await journals.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = bill.BillDate,
                DocumentDate = bill.BillDate,
                Description = $"Import customs bill {bill.BillNumber}",
                SourceDocumentType = Source,
                SourceDocumentId = bill.Id,
                DocumentNumber = bill.BillNumber,
                Lines = lines,
            },
            actor,
            cancellationToken).ConfigureAwait(false);
        return written.Entry.Id;
    }

    private async Task<List<JournalPostingLine>> LinesAsync(CustomsImportBill bill, string accounting, CancellationToken cancellationToken)
    {
        var setup = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var payable = await OwnAccountAsync(setup?.CustomsPayableAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw CustomsErrors.PayableAccountMissing();
        var duty = CustomsDossierCalculator.Round(bill.DutyAmount);
        var vat = CustomsDossierCalculator.Round(bill.ImportVatAmount);
        List<JournalPostingLine> lines = [];
        if (duty != 0m)
        {
            var expense = await OwnAccountAsync(setup?.DutyExpenseAccountId, cancellationToken).ConfigureAwait(false)
                ?? throw CustomsErrors.DutyAccountMissing();
            lines.Add(new JournalPostingLine { AccountId = expense, DebitAmount = duty, Currency = accounting });
        }

        if (vat != 0m)
        {
            lines.Add(new JournalPostingLine
            {
                AccountId = await InputVatAccountAsync(setup?.ImportVatAccountId, cancellationToken).ConfigureAwait(false),
                DebitAmount = vat,
                Currency = accounting,
                VatBaseAmount = CustomsDossierCalculator.Round(bill.CustomsValue + bill.DutyAmount + bill.AncillaryCosts),
                VatTaxAmount = vat,
                VatRatePercent = bill.VatRate,
            });
        }

        if (lines.Count == 0)
        {
            throw CustomsErrors.ImportBillNothingToPost();
        }

        lines.Add(new JournalPostingLine { AccountId = payable, CreditAmount = duty + vat, Currency = accounting });
        return lines;
    }

    private async Task<Guid?> OwnAccountAsync(Guid? accountId, CancellationToken cancellationToken) =>
        accountId is { } id && await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not null ? id : null;

    /// <summary>The account must be one the VAT return of the country of the company reads.</summary>
    /// <param name="configured">The account of the customs settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">It is no input VAT account.</exception>
    private async Task<Guid> InputVatAccountAsync(Guid? configured, CancellationToken cancellationToken)
    {
        var company = tenant.TenantId is { } companyId ? await tenants.GetByIdAsync(companyId, cancellationToken).ConfigureAwait(false) : null;
        var country = string.IsNullOrWhiteSpace(company?.Country) ? "IT" : company.Country;
        var values = await vatAccounts.SettingsAsync(cancellationToken).ConfigureAwait(false);
        var inputs = (await vatAccounts.EffectiveAsync(values, country, cancellationToken).ConfigureAwait(false)).InputVatAccountIds;
        var chosen = configured?.ToString() ?? (inputs.Count > 0 ? inputs[0] : null);
        return chosen is not null && inputs.Contains(chosen, StringComparer.OrdinalIgnoreCase) && Guid.TryParse(chosen, out var id)
            ? id
            : throw CustomsErrors.ImportVatAccountInvalid();
    }
}
