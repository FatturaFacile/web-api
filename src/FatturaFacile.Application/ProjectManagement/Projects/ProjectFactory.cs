// <copyright file="ProjectFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Adds a new project with its phases, milestones and audit entry; the caller saves.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The projects.</param>
/// <param name="phases">The phases.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="journal">The audit trail.</param>
public sealed class ProjectFactory(
    PrjAccess access,
    IRepository<PrjProject> projects,
    IRepository<PrjPhase> phases,
    IRepository<PrjMilestone> milestones,
    PrjJournal journal)
{
    /// <summary>Adds the project of a validated command.</summary>
    /// <param name="request">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The project.</returns>
    public Task<PrjProject> AddAsync(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AddCoreAsync(request, cancellationToken);
    }

    private static PrjProject Build(CreateProjectCommand request) => new()
    {
        ProjectNumber = request.ProjectNumber!,
        Name = request.Name.Value!,
        Description = request.Description.Value,
        ContactId = request.ContactId!.Value,
        ParentProjectId = request.ParentProjectId,
        CostCenterId = request.CostCenterId,
        ProjectManagerUserId = request.ProjectManagerUserId.Value!.Value,
        ProjectType = request.ProjectType!,
        BillingMethod = request.BillingMethod.Value!,
        RevenueRecognitionMethod = request.RevenueRecognitionMethod.Value,
        Currency = request.Currency ?? "EUR",
        ContractValue = Math.Round(request.ContractValue.Value!.Value, 2, MidpointRounding.AwayFromZero),
        CupCode = request.CupCode.Value,
        CigCode = request.CigCode.Value,
        SdiReferenceBlock = request.SdiReferenceBlock.Value ?? "contract",
        SectorType = request.SectorType.Value ?? "general",
        WorkingDaysMask = request.WorkingDaysMask.Value ?? "1111100",
        NonWorkingDates = request.NonWorkingDates.Value is { } dates ? JsonSerializer.Serialize(dates) : null,
        AutoSchedule = request.AutoSchedule.Value ?? true,
        TargetMarginPercent = request.TargetMarginPercent.Value,
        PlannedStartDate = request.PlannedStartDate.Value!.Value,
        PlannedEndDate = request.PlannedEndDate.Value!.Value,
    };

    private async Task<PrjProject> AddCoreAsync(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var number = request.ProjectNumber!;
        if (await projects.AnyAsync(p => p.ProjectNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.NumberUsed();
        }

        var project = Build(request);
        await projects.AddAsync(project, cancellationToken).ConfigureAwait(false);
        for (var index = 0; index < request.Phases.Count; index++)
        {
            var input = request.Phases[index];
            var phase = new PrjPhase
            {
                ProjectId = project.Id,
                Name = input.Name!,
                SequenceOrder = input.SequenceOrder ?? (index + 1),
                PlannedStartDate = input.PlannedStartDate ?? project.PlannedStartDate,
                PlannedEndDate = input.PlannedEndDate ?? project.PlannedEndDate,
            };
            await phases.AddAsync(phase, cancellationToken).ConfigureAwait(false);
        }

        foreach (var input in request.Milestones)
        {
            var milestone = new PrjMilestone
            {
                ProjectId = project.Id,
                Name = input.Name!,
                MilestoneDate = input.MilestoneDate!.Value,
                BillingAmount = Math.Round(input.BillingAmount ?? 0m, 2, MidpointRounding.AwayFromZero),
                BillingPercentage = Math.Round(input.BillingPercentage ?? 0m, 2, MidpointRounding.AwayFromZero),
            };
            await milestones.AddAsync(milestone, cancellationToken).ConfigureAwait(false);
        }

        var after = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["project_number"] = project.ProjectNumber,
            ["name"] = project.Name,
            ["contract_value"] = project.ContractValue,
            ["status"] = project.Status,
        };
        await journal.RecordAsync(project, "project_created", $"Created project {project.ProjectNumber}: {project.Name}", before: null, after, cancellationToken).ConfigureAwait(false);
        return project;
    }
}
