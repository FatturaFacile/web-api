// <copyright file="ListPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ListPoliciesQuery"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="rules">The policy rules.</param>
/// <param name="actors">The actors.</param>
public sealed class ListPoliciesQueryHandler(IRepository<ExpensePolicy> policies, IRepository<ExpensePolicyRule> rules, ExpenseActors actors)
    : IRequestHandler<ListPoliciesQuery, IReadOnlyList<ExpensePolicyDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<ExpensePolicyDto>> Handle(ListPoliciesQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var rows = (await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.Jurisdiction, StringComparer.Ordinal)
            .ThenBy(p => p.Code, StringComparer.Ordinal)
            .ThenBy(p => p.Id)
            .ToList();
        var ids = rows.ConvertAll(p => p.Id);
        var limits = ids.Count == 0
            ? []
            : await rules.ListAsync(r => ids.Contains(r.PolicyId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(p => new ExpensePolicyDto(
                p.Id,
                p.Code,
                p.Name,
                p.Jurisdiction,
                p.IsActive,
                p.DuplicateDetection,
                p.BlockNonTraceable,
                p.ReceiptThreshold,
                p.MileageRatePerKm,
                p.PerDiemDailyLimit,
                [.. limits.Where(r => r.PolicyId == p.Id).OrderBy(r => r.Id).Select(r => new ExpensePolicyRuleDto(r.Id, r.CategoryCode, r.RuleType, r.LimitAmount, r.Severity))])),
        ];
    }
}
