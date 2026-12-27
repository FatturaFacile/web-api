// <copyright file="GovernanceActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>The lookups, term rule and presentation of remediation actions.</summary>
/// <param name="actions">The actions.</param>
/// <param name="findings">The findings.</param>
/// <param name="directory">The member names.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GovernanceActions(
    IRepository<GovAction> actions,
    IRepository<GovFinding> findings,
    GovernanceDirectory directory,
    GovernanceClock clock,
    IMapper mapper)
{
    /// <summary>Gets an action of the company or refuses with 404.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The action.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The action does not exist.</exception>
    public async Task<GovAction> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var action = await actions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return action is { IsDeleted: false } ? action : throw GovernanceErrors.ActionNotFound();
    }

    /// <summary>Refuses a due date in the past or later than the term of the severity of the finding.</summary>
    /// <param name="severity">The severity of the finding.</param>
    /// <param name="dueDate">The due date.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The date is not allowed.</exception>
    public void EnsureTerm(string severity, DateOnly dueDate)
    {
        var today = clock.Today;
        if (dueDate < today)
        {
            throw GovernanceErrors.ActionDueDatePast();
        }

        var days = GovSeverities.MaxActionDays[severity];
        if (dueDate > today.AddDays(days))
        {
            throw GovernanceErrors.ActionTermTooLong(severity, days, today.AddDays(days));
        }
    }

    /// <summary>Presents actions with their people, lateness and finding.</summary>
    /// <param name="rows">The actions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<GovActionDto>> PresentAsync(IReadOnlyList<GovAction> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentManyAsync(rows, cancellationToken);
    }

    /// <summary>Presents one action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<GovActionDto> PresentAsync(GovAction action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        return PresentOneAsync(action, cancellationToken);
    }

    private async Task<GovActionDto> PresentOneAsync(GovAction action, CancellationToken cancellationToken) =>
        (await PresentAsync([action], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<GovActionDto>> PresentManyAsync(IReadOnlyList<GovAction> rows, CancellationToken cancellationToken)
    {
        var people = await directory.ReferencesAsync(rows.SelectMany(a => new[] { a.OwnerId, a.CompletedBy, a.VerifiedBy }), cancellationToken).ConfigureAwait(false);
        List<Guid> ids = [.. rows.Select(a => a.FindingId).Distinct()];
        var parents = (await findings.ListAsync(f => ids.Contains(f.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(f => f.Id);
        var today = clock.Today;
        return
        [
            .. rows.Select(a => mapper.Map<GovActionDto>(a) with
            {
                Owner = people[a.OwnerId],
                CompletedBy = a.CompletedBy is { } completer ? people[completer] : null,
                VerifiedBy = a.VerifiedBy is { } verifier ? people[verifier] : null,
                IsOverdue = GovActionStatuses.StillOpen.Contains(a.Status, StringComparer.Ordinal) && a.DueDate < today,
                Finding = parents.TryGetValue(a.FindingId, out var f) ? new GovActionFindingDto(f.Id, f.Code, f.Title, f.Severity) : null,
            }),
        ];
    }
}
