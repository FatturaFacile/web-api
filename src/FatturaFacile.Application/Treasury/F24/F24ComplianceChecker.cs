// <copyright file="F24ComplianceChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>
/// The formal checks of the telematic channel (Laravel "F24ComplianceChecker"): credit register, yearly ceiling, compliance visto, the
/// imu balance and the debit account.
/// </summary>
/// <param name="credits">The credit register.</param>
/// <param name="delegations">The delegations.</param>
/// <param name="lines">The lines.</param>
/// <param name="bankAccounts">The bank accounts.</param>
public sealed partial class F24ComplianceChecker(
    IRepository<F24TaxCredit> credits,
    IRepository<F24Delegation> delegations,
    IRepository<F24DelegationLine> lines,
    IRepository<BankAccount> bankAccounts)
{
    /// <summary>The yearly ceiling of the compensation (art. 34 L. 388/2000), in euro.</summary>
    public const decimal YearlyCompensationCeiling = 2_000_000m;

    /// <summary>The VAT credit above which the visto is needed (art. 10 DL 78/2009), in euro.</summary>
    public const decimal VatVistoThreshold = 5_000m;

    private static readonly string[] FiledStatuses =
        [F24DelegationStatuses.Generated, F24DelegationStatuses.Submitted, F24DelegationStatuses.Settled, F24DelegationStatuses.Paid];

    [GeneratedRegex(@"^60\d{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex VatCode { get; }

    /// <summary>Checks a delegation.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="rows">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The problems.</returns>
    public Task<IReadOnlyList<F24Issue>> CheckAsync(F24Delegation delegation, IReadOnlyList<F24DelegationLine> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(rows);
        return CheckCoreAsync(delegation, rows, cancellationToken);
    }

    private static bool SameCredit(string code, string year, string otherCode, string otherYear) =>
        string.Equals(code, otherCode, StringComparison.Ordinal) && string.Equals(year, otherYear, StringComparison.Ordinal);

    private static string? IbanProblem(string iban)
    {
        if (!IbanValidator.IsValid(iban))
        {
            return "iban_invalid";
        }

        var cin = ItalianBankCoordinates.HasValidCin(iban) ? null : "cin_invalid";
        return ItalianBankCoordinates.IsItalian(iban) ? cin : "iban_not_italian";
    }

    private async Task<IReadOnlyList<F24Issue>> CheckCoreAsync(F24Delegation delegation, IReadOnlyList<F24DelegationLine> rows, CancellationToken cancellationToken)
    {
        var issues = new List<F24Issue>();
        if (rows.Where(l => string.Equals(l.Section, F24Sections.Imu, StringComparison.Ordinal)).Sum(l => l.DebitAmount - l.CreditAmount) < 0m)
        {
            issues.Add(F24DelegationRules.Issue("lines", "section_negative", ("section", F24Sections.Imu)));
        }

        await CheckCreditsAsync(delegation, rows, issues, cancellationToken).ConfigureAwait(false);
        await CheckAccountAsync(delegation, issues, cancellationToken).ConfigureAwait(false);
        return issues;
    }

    private async Task CheckCreditsAsync(F24Delegation delegation, IReadOnlyList<F24DelegationLine> rows, List<F24Issue> issues, CancellationToken cancellationToken)
    {
        var register = await credits.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var vatCredit = 0m;
        var total = 0m;
        for (var index = 0; index < rows.Count; index++)
        {
            var line = rows[index];
            if (line.CreditAmount <= 0m)
            {
                continue;
            }

            total += line.CreditAmount;
            var year = line.ReferenceYear ?? string.Empty;
            var path = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".credit_amount";
            var credit = register.FirstOrDefault(c => SameCredit(c.TaxCode, c.ReferenceYear, line.TaxCode, year));
            if (credit is null)
            {
                issues.Add(F24DelegationRules.Issue(path, "credit_not_registered", ("code", line.TaxCode), ("year", year)));
            }
            else if (rows.Where(l => SameCredit(l.TaxCode, l.ReferenceYear ?? string.Empty, line.TaxCode, year)).Sum(l => l.CreditAmount) > credit.RemainingAmount)
            {
                issues.Add(F24DelegationRules.Issue(path, "credit_exceeds_available", ("code", line.TaxCode), ("year", year), ("available", F24DelegationRules.Amount(credit.RemainingAmount))));
            }

            if (string.Equals(line.Section, F24Sections.Erario, StringComparison.Ordinal) && VatCode.IsMatch(line.TaxCode))
            {
                vatCredit += line.CreditAmount;
            }
        }

        if (vatCredit > VatVistoThreshold && !delegation.HasComplianceVisto)
        {
            issues.Add(F24DelegationRules.Issue("has_compliance_visto", "visto_required", ("threshold", F24DelegationRules.Amount(VatVistoThreshold))));
        }

        if (total > 0m)
        {
            var used = await UsedInYearAsync(delegation, cancellationToken).ConfigureAwait(false);
            if (used + total > YearlyCompensationCeiling)
            {
                issues.Add(F24DelegationRules.Issue("lines", "compensation_ceiling", ("ceiling", F24DelegationRules.Amount(YearlyCompensationCeiling)), ("used", F24DelegationRules.Amount(used))));
            }
        }
    }

    private async Task<decimal> UsedInYearAsync(F24Delegation delegation, CancellationToken cancellationToken)
    {
        var from = new DateOnly(delegation.PaymentDate.Year, 1, 1);
        var to = new DateOnly(delegation.PaymentDate.Year, 12, 31);
        var id = delegation.Id;
        var filed = await delegations.ListAsync(d => d.Id != id && d.PaymentDate >= from && d.PaymentDate <= to && FiledStatuses.Contains(d.Status), cancellationToken).ConfigureAwait(false);
        var ids = filed.Select(d => d.Id).ToList();
        var rows = await lines.ListAsync(l => ids.Contains(l.F24DelegationId), cancellationToken).ConfigureAwait(false);
        return rows.Sum(l => l.CreditAmount);
    }

    private async Task CheckAccountAsync(F24Delegation delegation, List<F24Issue> issues, CancellationToken cancellationToken)
    {
        if (delegation.TotalPayable == 0m)
        {
            return;
        }

        var account = delegation.BankAccountId is { } id ? await bankAccounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var code = account is null ? "bank_account_required" : IbanProblem(IbanValidator.Normalize(account.Iban));
        if (code is not null)
        {
            issues.Add(F24DelegationRules.Issue("bank_account_id", code));
        }
    }
}
