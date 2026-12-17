// <copyright file="TimesheetRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Resolves rates: project person, project role, company person, company role, then the project resource.</summary>
/// <param name="cards">The rate cards.</param>
/// <param name="resources">The project resources.</param>
/// <param name="staff">The human resources data.</param>
[SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicates translated to SQL.")]
public sealed class TimesheetRates(IRepository<PrjRateCard> cards, IRepository<PrjResource> resources, TimesheetStaff staff)
{
    /// <summary>Prices the hours of a person.</summary>
    /// <param name="project">The project.</param>
    /// <param name="userId">The person.</param>
    /// <param name="role">The role the WBS node requires.</param>
    /// <param name="date">The day worked.</param>
    /// <param name="isBillable">Whether the hours are billed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rates.</returns>
    /// <exception cref="FieldRuleViolationException">A rule is broken.</exception>
    public Task<TimesheetRate> ResolveAsync(PrjProject project, Guid userId, string? role, DateOnly date, bool isBillable, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return ResolveCoreAsync(project, userId, role, date, isBillable, cancellationToken);
    }

    private async Task<TimesheetRate> ResolveCoreAsync(PrjProject project, Guid userId, string? role, DateOnly date, bool isBillable, CancellationToken cancellationToken)
    {
        var projectId = project.Id;
        var valid = await cards
            .ListAsync(
                c => (c.ValidFrom == null || c.ValidFrom <= date) && (c.ValidTo == null || c.ValidTo >= date)
                    && (c.ProjectId == null || c.ProjectId == projectId) && (c.UserId == null || c.UserId == userId),
                cancellationToken)
            .ConfigureAwait(false);
        var card = valid
            .Where(c => c.UserId != null || (role != null && string.Equals(c.Role, role, StringComparison.Ordinal)))
            .OrderBy(c => c.ProjectId == null)
            .ThenBy(c => c.UserId == null)
            .ThenByDescending(c => c.ValidFrom)
            .FirstOrDefault();

        var cost = card?.CostRate;
        var charge = card?.BillRate;
        if (card is null)
        {
            var found = await resources.ListAsync(r => r.UserId == userId && r.IsActive, cancellationToken).ConfigureAwait(false);
            if (found.Count > 0)
            {
                cost = found[0].InternalHourlyCost;
                charge = found[0].BillingHourlyRate;
            }
        }

        // A rate agreed for this person on this project wins over the cost known to human resources.
        if (card?.ProjectId is null || card.UserId is null)
        {
            cost = await staff.HourlyCostAsync(userId, date, cancellationToken).ConfigureAwait(false) ?? cost;
        }

        var billed = isBillable ? charge : 0m;
        return cost is { } known && billed is { } price
            ? new TimesheetRate(CostFigures.Amount(known), CostFigures.Amount(price), role)
            : throw TimesheetErrors.RateMissing();
    }
}
