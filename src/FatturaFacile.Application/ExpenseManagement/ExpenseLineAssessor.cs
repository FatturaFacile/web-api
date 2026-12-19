// <copyright file="ExpenseLineAssessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Assesses an expense line: the fiscal rules of the jurisdiction, the policy and the duplicates decide the VAT to recover and the violations.</summary>
/// <param name="strategies">The fiscal strategies.</param>
/// <param name="policies">The policy evaluator.</param>
/// <param name="duplicates">The duplicate detector.</param>
/// <param name="categories">The categories.</param>
public sealed class ExpenseLineAssessor(
    ExpenseStrategyRegistry strategies,
    ExpensePolicyEvaluator policies,
    ExpenseDuplicateDetector duplicates,
    IRepository<ExpenseCategory> categories)
{
    /// <summary>Finds an offered category.</summary>
    /// <param name="id">The category.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The category found.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The category does not exist or is not offered.</exception>
    public async Task<ExpenseCategory> CategoryAsync(Guid id, CancellationToken cancellationToken) =>
        await categories.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { IsActive: true } category
            ? category
            : throw ExpenseErrors.CategoryNotFound();

    /// <summary>Assesses a line again with its own category, after something about it changed.</summary>
    /// <param name="report">The report of the line.</param>
    /// <param name="line">The line, which is updated; the caller saves it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReassessAsync(ExpenseReport report, ExpenseLine line, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(line);
        return ReassessCoreAsync(report, line, cancellationToken);
    }

    /// <summary>Assesses a line.</summary>
    /// <param name="report">The report of the line.</param>
    /// <param name="line">The line, which is updated; the caller saves it.</param>
    /// <param name="category">The category of the line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AssessAsync(ExpenseReport report, ExpenseLine line, ExpenseCategory category, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(category);
        return AssessCoreAsync(report, line, category, cancellationToken);
    }

    private async Task ReassessCoreAsync(ExpenseReport report, ExpenseLine line, CancellationToken cancellationToken)
    {
        var category = await CategoryAsync(line.CategoryId, cancellationToken).ConfigureAwait(false);
        await AssessCoreAsync(report, line, category, cancellationToken).ConfigureAwait(false);
    }

    private async Task AssessCoreAsync(ExpenseReport report, ExpenseLine line, ExpenseCategory category, CancellationToken cancellationToken)
    {
        var policy = await policies.PolicyForAsync(report.Jurisdiction, cancellationToken).ConfigureAwait(false);
        var assessment = strategies.For(report.Jurisdiction).AssessLine(new ExpenseLineFacts(
            category.Code,
            category.IsMeal,
            category.IsLodging,
            category.IsTransport,
            category.VatRecoverable,
            line.PaymentMethod,
            line.IsTraceablePayment,
            line.AmountInBaseCurrency,
            line.VatAmount,
            line.MerchantTaxId,
            policy?.Policy.BlockNonTraceable ?? false));
        List<ExpenseViolation> violations = [.. assessment.Violations, .. await policies.EvaluateAsync(report, line, category, policy, cancellationToken).ConfigureAwait(false)];
        if (policy?.Policy.DuplicateDetection ?? true)
        {
            violations.AddRange(await duplicates.FindAsync(line.ReceiptSha256, line.MerchantName, line.ExpenseDate, line.AmountInBaseCurrency, line.Id, cancellationToken).ConfigureAwait(false));
        }

        line.VatRecoverableAmount = assessment.VatRecoverableAmount;
        line.IsTraceablePayment = assessment.IsTraceable;
        line.IsTaxableBenefit = assessment.IsTaxableBenefit;
        line.PolicyViolationsJson = ExpenseViolations.Serialize(violations);
    }
}
