// <copyright file="GovernanceSodPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>Presents the violations and exceptions with their rule and people.</summary>
/// <param name="rules">The rules.</param>
/// <param name="directory">The member names.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GovernanceSodPresenter(IRepository<GovSodRule> rules, GovernanceDirectory directory, GovernanceClock clock, IMapper mapper)
{
    /// <summary>Presents violations.</summary>
    /// <param name="rows">The violations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<GovSodViolationDto>> PresentAsync(IReadOnlyList<GovSodViolation> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentViolationsAsync(rows, cancellationToken);
    }

    /// <summary>Presents exceptions.</summary>
    /// <param name="rows">The exceptions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<GovSodExceptionDto>> PresentAsync(IReadOnlyList<GovSodWaiver> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentWaiversAsync(rows, cancellationToken);
    }

    private static string StatusOf(GovSodWaiver row, DateOnly day)
    {
        var unrevoked = row.IsActiveOn(day) ? "active" : "expired";
        return row.RevokedAt is null ? unrevoked : "revoked";
    }

    private async Task<IReadOnlyDictionary<Guid, GovSodRule>> RulesAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        List<Guid> wanted = [.. ids.Distinct()];
        var found = wanted.Count == 0 ? [] : await rules.ListAsync(r => wanted.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(r => r.Id);
    }

    private async Task<IReadOnlyList<GovSodViolationDto>> PresentViolationsAsync(IReadOnlyList<GovSodViolation> rows, CancellationToken cancellationToken)
    {
        var known = await RulesAsync(rows.Select(r => r.RuleId), cancellationToken).ConfigureAwait(false);
        var people = await directory.ReferencesAsync(rows.Select(r => (Guid?)r.UserId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(row =>
            {
                var rule = known.GetValueOrDefault(row.RuleId);
                return mapper.Map<GovSodViolationDto>(row) with { RuleCode = rule?.Code, RuleTitle = rule?.Title, Severity = rule?.Severity, User = people.GetValueOrDefault(row.UserId) };
            }),
        ];
    }

    private async Task<IReadOnlyList<GovSodExceptionDto>> PresentWaiversAsync(IReadOnlyList<GovSodWaiver> rows, CancellationToken cancellationToken)
    {
        var known = await RulesAsync(rows.Select(r => r.RuleId), cancellationToken).ConfigureAwait(false);
        var people = await directory.ReferencesAsync(rows.SelectMany(r => new[] { (Guid?)r.UserId, r.ApprovedBy }), cancellationToken).ConfigureAwait(false);
        var today = clock.Today;
        return
        [
            .. rows.Select(row => mapper.Map<GovSodExceptionDto>(row) with
            {
                RuleCode = known.GetValueOrDefault(row.RuleId)?.Code,
                User = people.GetValueOrDefault(row.UserId),
                Approver = people.GetValueOrDefault(row.ApprovedBy),
                Status = StatusOf(row, today),
            }),
        ];
    }
}
