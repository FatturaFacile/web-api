// <copyright file="ExpensePolicyEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Checks an expense line against the expense policy of the jurisdiction: dates, receipts and the limits of the rules.</summary>
/// <param name="policies">The policies.</param>
/// <param name="rules">The policy rules.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="reports">The expense reports.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="clock">The clock.</param>
public sealed class ExpensePolicyEvaluator(
    IRepository<ExpensePolicy> policies,
    IRepository<ExpensePolicyRule> rules,
    IRepository<ExpenseLine> lines,
    IRepository<ExpenseReport> reports,
    IRepository<ExpenseReceipt> receipts,
    TimeProvider clock)
{
    /// <summary>The confidence of the text recognition under which a receipt is reported.</summary>
    public const decimal LowOcrConfidence = 0.6m;

    /// <summary>Finds the active policy of a jurisdiction: the one of the company comes before the shared one.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy with its rules, or null when there is none.</returns>
    public async Task<ExpenseResolvedPolicy?> PolicyForAsync(string jurisdiction, CancellationToken cancellationToken)
    {
        var rows = await policies.ListAsync(p => p.Jurisdiction == jurisdiction && p.IsActive, cancellationToken).ConfigureAwait(false);
        var policy = rows.OrderBy(p => p.TenantId is null ? 1 : 0).ThenBy(p => p.Code, StringComparer.Ordinal).FirstOrDefault();
        if (policy is null)
        {
            return null;
        }

        var set = await rules.ListAsync(r => r.PolicyId == policy.Id, cancellationToken).ConfigureAwait(false);
        return new ExpenseResolvedPolicy(policy, [.. set.OrderBy(r => r.Id)]);
    }

    /// <summary>Checks a line against the policy.</summary>
    /// <param name="report">The report of the line.</param>
    /// <param name="line">The line.</param>
    /// <param name="category">The category of the line.</param>
    /// <param name="policy">The policy, when there is one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The violations.</returns>
    public Task<IReadOnlyList<ExpenseViolation>> EvaluateAsync(ExpenseReport report, ExpenseLine line, ExpenseCategory category, ExpenseResolvedPolicy? policy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(category);
        return EvaluateCoreAsync(report, line, category, policy, cancellationToken);
    }

    private static ExpenseViolation? ItemCap(decimal amount, ExpenseCategory category, ExpensePolicyRule rule) =>
        amount > rule.LimitAmount
            ? ExpenseViolations.Create(
                "exceeds_item_cap",
                rule.Severity,
                ("limit", ExpenseMoney.Text(rule.LimitAmount)),
                ("amount", ExpenseMoney.Text(amount)),
                ("category", category.Code))
            : null;

    private async Task<IReadOnlyList<ExpenseViolation>> EvaluateCoreAsync(ExpenseReport report, ExpenseLine line, ExpenseCategory category, ExpenseResolvedPolicy? policy, CancellationToken cancellationToken)
    {
        List<ExpenseViolation> violations = [];
        var amount = line.AmountInBaseCurrency;
        var date = line.ExpenseDate;
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        if (date > today)
        {
            violations.Add(ExpenseViolations.Create("future_date", ExpenseSeverities.Blocking));
        }

        if (date < report.PeriodStart || date > report.PeriodEnd)
        {
            violations.Add(ExpenseViolations.Create(
                "outside_report_period",
                ExpenseSeverities.Warning,
                ("from", report.PeriodStart.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)),
                ("to", report.PeriodEnd.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture))));
        }

        if (policy?.Policy.MaxAgeDays is { } maxAge && date < today.AddDays(-maxAge))
        {
            violations.Add(ExpenseViolations.Create(
                "expense_too_old",
                ExpenseSeverities.Warning,
                ("max_age_days", maxAge.ToString(System.Globalization.CultureInfo.InvariantCulture))));
        }

        var threshold = policy?.Policy.ReceiptThreshold ?? 0m;
        if (category.RequiresReceipt && line.ReceiptId is null && amount > threshold && !category.IsMileage)
        {
            violations.Add(ExpenseViolations.Create("receipt_required", ExpenseSeverities.Blocking, ("threshold", ExpenseMoney.Text(threshold))));
        }

        if (line.ReceiptId is { } receiptId)
        {
            var receipt = await receipts.GetByIdAsync(receiptId, cancellationToken).ConfigureAwait(false);
            if (receipt?.OcrConfidence is { } confidence && confidence < LowOcrConfidence)
            {
                violations.Add(ExpenseViolations.Create("low_ocr_confidence", ExpenseSeverities.Warning, ("confidence", ExpenseMoney.Text(confidence, 4))));
            }
        }

        foreach (var rule in policy?.Rules ?? [])
        {
            if (rule.CategoryCode is not null && !string.Equals(rule.CategoryCode, category.Code, StringComparison.Ordinal))
            {
                continue;
            }

            var violation = string.Equals(rule.RuleType, ExpensePolicyRuleTypes.MaxPerDay, StringComparison.Ordinal)
                ? await DailyCapAsync(report, line, category, rule, cancellationToken).ConfigureAwait(false)
                : ItemCap(amount, category, rule);
            if (violation is not null)
            {
                violations.Add(violation);
            }
        }

        return violations;
    }

    private async Task<ExpenseViolation?> DailyCapAsync(ExpenseReport report, ExpenseLine line, ExpenseCategory category, ExpensePolicyRule rule, CancellationToken cancellationToken)
    {
        var owned = await reports.ListAsync(r => r.UserId == report.UserId && r.Status != ExpenseReportStatuses.Cancelled, cancellationToken).ConfigureAwait(false);
        var ids = owned.Select(r => r.Id).ToList();
        var date = line.ExpenseDate;
        var sameDay = await lines.ListAsync(l => ids.Contains(l.ExpenseReportId) && l.ExpenseDate == date, cancellationToken).ConfigureAwait(false);
        var total = sameDay
            .Where(l => l.Id != line.Id && (rule.CategoryCode is null || l.CategoryId == category.Id))
            .Sum(l => l.AmountInBaseCurrency) + line.AmountInBaseCurrency;
        return total > rule.LimitAmount
            ? ExpenseViolations.Create(
                "exceeds_daily_cap",
                rule.Severity,
                ("limit", ExpenseMoney.Text(rule.LimitAmount)),
                ("total", ExpenseMoney.Text(total)),
                ("category", category.Code))
            : null;
    }
}
