// <copyright file="UpdateProjectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Handles <see cref="UpdateProjectCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="book">The book.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="costs">The cost entries.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateProjectCommandHandler(PrjAccess access, ProjectBook book, PrjJournal journal, IRepository<PrjCostEntry> costs, IUnitOfWork unitOfWork) : IRequestHandler<UpdateProjectCommand, ProjectDto>
{
    /// <inheritdoc/>
    public Task<ProjectDto> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(PrjProject project, UpdateProjectCommand request)
    {
        project.Name = request.Name.Value ?? project.Name;
        project.ProjectManagerUserId = request.ProjectManagerUserId.Value ?? project.ProjectManagerUserId;
        project.BillingMethod = request.BillingMethod.Value ?? project.BillingMethod;
        project.ContractValue = request.ContractValue.Value is { } value ? Math.Round(value, 2, MidpointRounding.AwayFromZero) : project.ContractValue;
        project.ProgressPercentage = request.ProgressPercentage.Value ?? project.ProgressPercentage;
        project.PlannedStartDate = request.PlannedStartDate.Value ?? project.PlannedStartDate;
        project.PlannedEndDate = request.PlannedEndDate.Value ?? project.PlannedEndDate;
        project.SdiReferenceBlock = request.SdiReferenceBlock.Value ?? project.SdiReferenceBlock;
        project.SectorType = request.SectorType.Value ?? project.SectorType;
        project.WorkingDaysMask = request.WorkingDaysMask.Value ?? project.WorkingDaysMask;
        project.AutoSchedule = request.AutoSchedule.Value ?? project.AutoSchedule;
        ApplyNullable(project, request);
    }

    private static void ApplyNullable(PrjProject project, UpdateProjectCommand request)
    {
        if (request.Description.HasValue)
        {
            project.Description = request.Description.Value;
        }

        if (request.RevenueRecognitionMethod.HasValue)
        {
            project.RevenueRecognitionMethod = request.RevenueRecognitionMethod.Value;
        }

        if (request.CupCode.HasValue)
        {
            project.CupCode = request.CupCode.Value;
        }

        if (request.CigCode.HasValue)
        {
            project.CigCode = request.CigCode.Value;
        }

        if (request.TargetMarginPercent.HasValue)
        {
            project.TargetMarginPercent = request.TargetMarginPercent.Value;
        }

        if (request.NonWorkingDates.HasValue)
        {
            project.NonWorkingDates = request.NonWorkingDates.Value is { } dates ? JsonSerializer.Serialize(dates) : null;
        }
    }

    private static Dictionary<string, object?> Snapshot(PrjProject project) => new(StringComparer.Ordinal)
    {
        ["name"] = project.Name,
        ["planned_start_date"] = project.PlannedStartDate,
        ["planned_end_date"] = project.PlannedEndDate,
        ["contract_value"] = project.ContractValue,
        ["progress_percentage"] = project.ProgressPercentage,
        ["project_manager_user_id"] = project.ProjectManagerUserId,
        ["billing_method"] = project.BillingMethod,
        ["revenue_recognition_method"] = project.RevenueRecognitionMethod,
        ["cup_code"] = project.CupCode,
        ["cig_code"] = project.CigCode,
    };

    private async Task<ProjectDto> HandleCoreAsync(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        if (PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
        {
            throw PrjErrors.ProjectClosed(project.Status);
        }

        if (request.ContractValue.Value is { } value && value != project.ContractValue
            && project.Status is not (PrjVocabulary.Draft or PrjVocabulary.Planned or PrjVocabulary.Approved))
        {
            throw PrjErrors.ContractValueLocked();
        }

        if ((request.PlannedEndDate.Value ?? project.PlannedEndDate) < (request.PlannedStartDate.Value ?? project.PlannedStartDate))
        {
            throw PrjErrors.EndBeforeStart();
        }

        if (request.RevenueRecognitionMethod.HasValue
            && !string.Equals(request.RevenueRecognitionMethod.Value, project.RevenueRecognitionMethod, StringComparison.Ordinal)
            && await costs.AnyAsync(c => c.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
        {
            throw CostingErrors.RecognitionLocked();
        }

        var before = Snapshot(project);
        Apply(project, request);
        await journal.RecordAsync(project, "project_updated", "Project master data updated", before, Snapshot(project), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(project, cancellationToken).ConfigureAwait(false);
    }
}
