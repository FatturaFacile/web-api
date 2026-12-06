// <copyright file="PayrollBucketBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Turns the amounts of a payroll run into what is posted to each account (Laravel "PayrollLedgerService::lines"):
/// salary cost, employer cost and expense allowances are debited; the payout, social contributions, taxes and benefits in kind are
/// credited. No account is assumed: a missing mapping refuses the posting. A code with its own account replaces the account of its role.
/// </summary>
public sealed class PayrollBucketBuilder
{
    /// <summary>
    /// The rounding of a payout moves it by less than this per payslip.
    /// </summary>
    public const decimal RoundingPerPayslip = 0.03m;

    private readonly List<Bucket> _buckets = [];

    /// <summary>
    /// Builds the buckets of a run.
    /// </summary>
    /// <param name="settings">The payroll ledger settings, if the tenant saved any.</param>
    /// <param name="payload">The payload of the run.</param>
    /// <returns>The buckets, in order of first use, with the rounding bucket last.</returns>
    /// <exception cref="Exceptions.RequestValidationException">An account is not configured, a code has no account, or the run does not balance.</exception>
    public static IReadOnlyList<PayrollBucket> Build(PayrollLedgerSetting? settings, PayrollPostingPayload payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        var builder = new PayrollBucketBuilder();
        return builder.Run(settings, payload);
    }

    private static bool Is(string kind, string expected) => string.Equals(kind, expected, StringComparison.Ordinal);

    private static Guid Account(PayrollLedgerSetting? settings, string field, string label) =>
        settings?.GetAccount(field) ?? throw PayrollPostingErrors.MissingAccount(label);

    private static Guid LiabilityAccount(PayrollLedgerSetting? settings, Guid? overrideAccount, string code, string kind) =>
        overrideAccount ?? CodeAccount(settings, code, kind);

    private static Guid CodeAccount(PayrollLedgerSetting? settings, string code, string kind) =>
        PayrollWageCodes.IsTax(code) ? Account(settings, PayrollAccountFields.TaxPayable, "tax payable") : SocialAccount(settings, code, kind);

    private static Guid SocialAccount(PayrollLedgerSetting? settings, string code, string kind) =>
        PayrollWageCodes.IsSocial(code)
            ? Account(settings, PayrollAccountFields.SocialPayable, "social contributions payable")
            : throw PayrollPostingErrors.UnmappedWageType(code, kind);

    private IReadOnlyList<PayrollBucket> Run(PayrollLedgerSetting? settings, PayrollPostingPayload payload)
    {
        var overrides = settings?.WageTypeAccounts;
        foreach (var (code, amount) in payload.AmountsByCode)
        {
            var value = Math.Abs(amount);
            if (value == 0m)
            {
                continue;
            }

            var kind = payload.Kinds.GetValueOrDefault(code) ?? WageTypeKind.Information;
            var own = overrides is not null && overrides.TryGetValue(code, out var mapped) ? mapped : null;
            Apply(settings, kind, code, amount < 0m, value, own);
        }

        if (payload.PayoutAmount > 0m)
        {
            Add(Account(settings, PayrollAccountFields.EmployeePayable, "employee payable"), credit: true, payload.PayoutAmount, "employee payable");
        }

        AddRounding(settings, payload.PayslipCount);
        return [.. _buckets.Select(b => new PayrollBucket(b.AccountId, b.Debit, b.Credit, b.Role))];
    }

    private void Apply(PayrollLedgerSetting? settings, string kind, string code, bool negative, decimal value, Guid? own)
    {
        if (Is(kind, WageTypeKind.Earning))
        {
            Add(own ?? Account(settings, PayrollAccountFields.SalaryExpense, "salary cost"), negative, value, "salary cost");
        }
        else if (Is(kind, WageTypeKind.NonCash))
        {
            Add(Account(settings, PayrollAccountFields.SalaryExpense, "salary cost"), credit: false, value, "salary cost");
            Add(own ?? Account(settings, PayrollAccountFields.NonCashBenefit, "benefit in kind"), credit: true, value, "benefit in kind");
        }
        else if (Is(kind, WageTypeKind.Expense))
        {
            Add(own ?? Account(settings, PayrollAccountFields.ExpenseAllowance, "expense allowance"), credit: false, value, "expense allowance");
        }
        else if (Is(kind, WageTypeKind.Deduction))
        {
            Add(LiabilityAccount(settings, own, code, kind), credit: true, value, "deduction");
        }
        else if (Is(kind, WageTypeKind.Employer))
        {
            Add(Account(settings, PayrollAccountFields.EmployerCost, "employer cost"), credit: false, value, "employer cost");
            Add(LiabilityAccount(settings, own, code, kind), credit: true, value, "contribution");
        }
    }

    private void AddRounding(PayrollLedgerSetting? settings, int payslips)
    {
        var difference = _buckets.Sum(b => b.Debit - b.Credit);
        if (difference == 0m)
        {
            return;
        }

        if (Math.Abs(difference) > RoundingPerPayslip * Math.Max(1, payslips))
        {
            throw PayrollPostingErrors.Unbalanced(decimal.Round(difference, 2, MidpointRounding.AwayFromZero).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
        }

        Add(Account(settings, PayrollAccountFields.Rounding, "payroll rounding"), credit: difference > 0m, Math.Abs(difference), "payroll rounding");
    }

    private void Add(Guid accountId, bool credit, decimal amount, string role)
    {
        var bucket = _buckets.Find(b => b.AccountId == accountId);
        if (bucket is null)
        {
            bucket = new Bucket(accountId, role);
            _buckets.Add(bucket);
        }

        if (credit)
        {
            bucket.Credit += amount;
        }
        else
        {
            bucket.Debit += amount;
        }
    }

    private sealed class Bucket(Guid accountId, string role)
    {
        public Guid AccountId { get; } = accountId;

        public string Role { get; } = role;

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }
    }
}
