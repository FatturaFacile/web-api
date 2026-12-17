// <copyright file="MilestoneBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Loads milestones and writes their fields.</summary>
/// <param name="milestones">The milestones.</param>
/// <param name="phases">The phases.</param>
public sealed class MilestoneBook(IRepository<PrjMilestone> milestones, IRepository<PrjPhase> phases)
{
    /// <summary>Writes the fields that were sent.</summary>
    /// <param name="milestone">The milestone.</param>
    /// <param name="fields">The fields.</param>
    public static void Apply(PrjMilestone milestone, MilestoneFields fields)
    {
        ArgumentNullException.ThrowIfNull(milestone);
        ArgumentNullException.ThrowIfNull(fields);
        milestone.Name = fields.Name.Value ?? milestone.Name;
        milestone.MilestoneDate = fields.MilestoneDate.Value ?? milestone.MilestoneDate;
        milestone.PhaseId = fields.PhaseId.Or(milestone.PhaseId);
        milestone.BillingAmount = Math.Round(fields.BillingAmount.Value ?? milestone.BillingAmount, 2, MidpointRounding.AwayFromZero);
        milestone.BillingPercentage = Math.Round(fields.BillingPercentage.Value ?? milestone.BillingPercentage, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Loads a milestone.</summary>
    /// <param name="id">The milestone.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The loaded record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The milestone does not exist.</exception>
    public async Task<PrjMilestone> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await milestones.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PrjErrors.MilestoneNotFound();

    /// <summary>Refuses a phase of another project.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="phaseId">The phase, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The phase belongs to another project.</exception>
    public async Task CheckPhaseAsync(Guid projectId, Guid? phaseId, CancellationToken cancellationToken)
    {
        if (phaseId is { } phase && !await phases.AnyAsync(p => p.Id == phase && p.ProjectId == projectId, cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.PhaseNotInProject();
        }
    }
}
