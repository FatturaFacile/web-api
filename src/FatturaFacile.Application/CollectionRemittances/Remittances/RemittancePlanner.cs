// <copyright file="RemittancePlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.CollectionRemittances.Eligible;
using FatturaFacile.Application.CollectionRemittances.Files;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Validates the receivables of a remittance and computes its advance, interest and commission.</summary>
/// <param name="portfolio">The open installments.</param>
/// <param name="accounts">The bank accounts.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="lines">The credit lines.</param>
/// <param name="debtors">The debtor data.</param>
/// <param name="company">The company.</param>
public sealed class RemittancePlanner(
    InstallmentPortfolio portfolio,
    IRepository<BankAccount> accounts,
    IRepository<Contact> contacts,
    IRepository<DirectDebitMandate> mandates,
    IRepository<BankCreditLine> lines,
    DebtorReader debtors,
    CollectionCompany company)
{
    /// <summary>Plans a remittance.</summary>
    /// <param name="input">The remittance.</param>
    /// <param name="batchNumber">The number used in the references.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<RemittancePlan> PlanAsync(RemittanceInput input, int batchNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return PlanCoreAsync(input, batchNumber, cancellationToken);
    }

    private static string DefaultMode(string type) => type switch
    {
        CollectionBatchTypes.InvoiceAdvance => AccountingModes.SubjectToCollection,
        CollectionBatchTypes.FactoringProSoluto => AccountingModes.ProSoluto,
        CollectionBatchTypes.FactoringProSolvendo => AccountingModes.ProSolvendo,
        _ => AccountingModes.AfterCollection,
    };

    private static bool Allowed(string type, string mode) => type switch
    {
        CollectionBatchTypes.InvoiceAdvance or CollectionBatchTypes.FactoringProSoluto or CollectionBatchTypes.FactoringProSolvendo =>
            string.Equals(mode, DefaultMode(type), StringComparison.Ordinal),
        _ => mode.IsAnyOf(AccountingModes.AfterCollection, AccountingModes.SubjectToCollection),
    };

    private static string? Facility(string type, string mode) => mode switch
    {
        AccountingModes.AfterCollection => null,
        AccountingModes.ProSoluto => CreditFacilityTypes.FactoringProSoluto,
        AccountingModes.ProSolvendo => CreditFacilityTypes.FactoringProSolvendo,
        _ => string.Equals(type, CollectionBatchTypes.InvoiceAdvance, StringComparison.Ordinal) ? CreditFacilityTypes.InvoiceAdvance : CreditFacilityTypes.SbfRiba,
    };

    private async Task<BankCreditLine> LineAsync(Guid accountId, string facility, DateOnly day, string currency, Guid? wanted, CancellationToken cancellationToken)
    {
        var found = await lines.ListAsync(l => l.CompanyBankAccountId == accountId && l.FacilityType == facility && l.Currency == currency && l.IsActive, cancellationToken).ConfigureAwait(false);
        return found
            .Where(l => (wanted ?? l.Id) == l.Id && !(day < l.ValidFrom) && !(day > l.ValidTo))
            .OrderBy(l => l.CreatedAt)
            .ThenBy(l => l.Id)
            .FirstOrDefault() ?? throw CollectionErrors.CreditLineMissing(facility);
    }

    private async Task<RemittancePlan> PlanCoreAsync(RemittanceInput input, int batchNumber, CancellationToken cancellationToken)
    {
        var type = input.BatchType!;
        var execution = input.ExecutionDate!.Value;
        var account = await accounts.GetByIdAsync(input.BankAccountId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw CollectionErrors.BankAccountNotFound();
        var mode = input.AccountingMode ?? DefaultMode(type);
        if (!Allowed(type, mode))
        {
            throw CollectionErrors.InvalidAccountingMode(type, mode);
        }

        var (country, name) = await company.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (!CollectionBatchTypes.For(country).Contains(type, StringComparer.Ordinal))
        {
            throw CollectionErrors.UnsupportedBatch(type, country);
        }

        var open = (await portfolio.OpenAsync(customerId: null, currency: null, dueFrom: null, dueTo: null, installmentId: null, cancellationToken).ConfigureAwait(false))
            .ToDictionary(r => r.Installment.Id);
        var missing = input.InstallmentIds.Where(id => !open.ContainsKey(id)).ToList();
        if (missing.Count > 0)
        {
            throw CollectionErrors.InstallmentNotEligible(string.Join(',', missing));
        }

        var rows = input.InstallmentIds.Select(id => open[id]).ToList();
        var ids = rows.Select(r => r.Invoice.ContactId).Distinct().ToList();
        var customers = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var active = await mandates.ListAsync(m => ids.Contains(m.CustomerId) && m.Status == MandateStatuses.Active, cancellationToken).ConfigureAwait(false);
        var addresses = await debtors.AddressesAsync(ids, cancellationToken).ConfigureAwait(false);

        var facility = Facility(type, mode);
        var line = facility is null ? null : await LineAsync(account.Id, facility, execution, account.Currency, input.CreditLineId, cancellationToken).ConfigureAwait(false);
        var percentage = line is null ? 0m : input.AdvancePercentage ?? line.AdvancePercentage;

        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        HashSet<Guid> used = [];
        HashSet<Guid> sequenced = [];
        List<PlannedEntry> entries = [];
        var interest = 0m;
        foreach (var row in rows)
        {
            var customer = customers.GetValueOrDefault(row.Invoice.ContactId);
            var check = RemittanceLineCheck.Of(type, customer, account.Id, active, used);
            var found = check.Errors.ToList();
            if (!string.Equals(row.Invoice.Currency, account.Currency, StringComparison.Ordinal))
            {
                found.Insert(0, "currency_mismatch");
            }

            if (found.Count > 0)
            {
                errors[row.Installment.Id.ToString()] = found;
            }

            var sequence = entries.Count + 1;
            var reference = string.Equals(type, CollectionBatchTypes.CbiRiba, StringComparison.Ordinal)
                ? string.Create(CultureInfo.InvariantCulture, $"{batchNumber % 10_000:0000}{sequence:000000}")
                : string.Create(CultureInfo.InvariantCulture, $"B{batchNumber % 1_000_000:000000}-{sequence:0000}-{row.Installment.Id.ToString("N")[^8..]}");
            var remitted = DebtorReader.Line(row.Invoice, customer, addresses.GetValueOrDefault(row.Invoice.ContactId), check.Mandate, row.OpenAmount, row.Installment.DueDate, reference);
            if (check.Mandate is { } mandate)
            {
                // A second collection of the same mandate inside one remittance is a recurrent one.
                if (!sequenced.Add(mandate.Id) && string.Equals(remitted.SequenceType, MandateSequenceTypes.First, StringComparison.Ordinal))
                {
                    remitted = remitted with { SequenceType = MandateSequenceTypes.Recurring };
                }

                if (mandate.SchemeType.IsAnyOf(MandateSchemes.LsvPlus, MandateSchemes.Bdd))
                {
                    remitted = remitted with { QrrReference = QrrReference.Build(mandate.EsrQrrReferencePrefix ?? string.Empty, string.Create(CultureInfo.InvariantCulture, $"{batchNumber % 1_000_000:000000}{sequence:0000}")) };
                }
            }

            var advance = RemittanceMath.Advance(row.OpenAmount, percentage);
            if (line is not null)
            {
                interest += RemittanceMath.Interest(advance, line.InterestRatePercentage, execution, row.Installment.DueDate, account.Currency);
            }

            entries.Add(new PlannedEntry(row.Installment.Id, row.Invoice.ContactId, remitted, check.Mandate, advance));
        }

        return new RemittancePlan
        {
            Country = country,
            CompanyName = name,
            Account = account,
            AccountingMode = mode,
            Entries = entries,
            CreditLine = line,
            TotalAmount = entries.Sum(e => e.Line.Amount),
            AdvancePercentage = percentage,
            AdvanceAmount = entries.Sum(e => e.Advance),
            Interest = interest,
            Commission = line?.CommissionFeeAmount ?? 0m,
            Errors = errors,
        };
    }
}
