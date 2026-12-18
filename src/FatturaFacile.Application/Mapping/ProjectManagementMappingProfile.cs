// <copyright file="ProjectManagementMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.ProjectManagement.Expenses;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Recognition;
using FatturaFacile.Application.ProjectManagement.Resources;
using FatturaFacile.Application.ProjectManagement.Retainer;
using FatturaFacile.Application.ProjectManagement.Schedule;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Application.ProjectManagement.Wbs;
using FatturaFacile.Application.ProjectManagement.Wip;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the projects module.</summary>
public sealed class ProjectManagementMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ProjectManagementMappingProfile"/> class.</summary>
    public ProjectManagementMappingProfile()
    {
        _ = CreateMap<PrjProject, ProjectDto>()
            .ForMember(d => d.NonWorkingDates, o => o.Ignore())
            .ForMember(d => d.Phases, o => o.Ignore())
            .ForMember(d => d.Milestones, o => o.Ignore());
        _ = CreateMap<PrjPhase, ProjectPhaseDto>();
        _ = CreateMap<PrjRetainerLedgerEntry, RetainerEntryDto>();
        _ = CreateMap<PrjRevenueRecognition, RevenueRecognitionDto>()
            .ForMember(d => d.EstimatedTotalCost, o => o.MapFrom(s => s.EstimatedTotalCostEac))
            .ForMember(d => d.CompletionPercentage, o => o.MapFrom(s => s.CostCompletionPercentage))
            .ForMember(d => d.PeriodRevenue, o => o.MapFrom(s => s.PeriodRevenueAdjustment));
        _ = CreateMap<PrjWipValuationRun, WipRunDto>();
        _ = CreateMap<PrjWipValuationRun, WipRunOutcomeDto>().ForMember(d => d.Replayed, o => o.Ignore());
        _ = CreateMap<PrjTimesheetPeriod, TimesheetPeriodDto>()
            .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.EmployeeUserId))
            .ForMember(d => d.IsEditable, o => o.MapFrom(s => s.Status == PrjTimesheetVocabulary.Draft || s.Status == PrjTimesheetVocabulary.Rejected));
        _ = CreateMap<PrjMilestone, ProjectMilestoneDto>();
        _ = CreateMap<PrjTimeEntry, TimeEntryDto>()
            .ForMember(d => d.ProjectTaskId, o => o.MapFrom(s => s.TaskId))
            .ForMember(d => d.IsLocked, o => o.MapFrom(s => s.Status != PrjTimesheetVocabulary.EntryDraft && s.Status != PrjTimesheetVocabulary.EntryRejected));
        _ = CreateMap<PrjActiveTimer, TimerDto>()
            .ForMember(d => d.ProjectName, o => o.Ignore())
            .ForMember(d => d.ProjectNumber, o => o.Ignore())
            .ForMember(d => d.WbsName, o => o.Ignore())
            .ForMember(d => d.ElapsedSeconds, o => o.Ignore())
            .ForMember(d => d.ServerTime, o => o.Ignore())
            .ForMember(d => d.StoppedEntry, o => o.Ignore());
        _ = CreateMap<PrjRateCard, RateCardDto>();
        _ = CreateMap<PrjExpenseReport, ExpenseReportDto>()
            .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.EmployeeUserId))
            .ForMember(d => d.IsEditable, o => o.MapFrom(s => PrjExpenseVocabulary.IsEditable(s.Status)))
            .ForMember(d => d.EmployeeName, o => o.Ignore())
            .ForMember(d => d.Items, o => o.Ignore());
        _ = CreateMap<PrjExpenseItem, ExpenseItemDto>()
            .ForMember(d => d.ReceiptName, o => o.MapFrom(s => s.ReceiptOriginalName))
            .ForMember(d => d.ReceiptUrl, o => o.MapFrom(s => s.ReceiptPath == null ? null : "/api/v1/projects/expenses/reports/" + s.ExpenseReportId.ToString("D") + "/items/" + s.Id.ToString("D") + "/receipt"));
        _ = CreateMap<PrjEvmSnapshot, EvmSnapshotDto>();
        _ = CreateMap<PrjTask, TaskDto>()
            .ForMember(d => d.Assignments, o => o.Ignore())
            .ForMember(d => d.Dependencies, o => o.Ignore());
        _ = CreateMap<PrjTaskAssignment, TaskAssignmentDto>();
        _ = CreateMap<PrjTaskDependency, TaskDependencyDto>();
        _ = CreateMap<PrjWbsNode, WbsNodeDto>();
        _ = CreateMap<PrjWbsNode, GanttNodeDto>()
            .ForMember(d => d.Depth, o => o.Ignore())
            .ForMember(d => d.IsSummary, o => o.Ignore())
            .ForMember(d => d.Baseline, o => o.Ignore());
        _ = CreateMap<PrjWbsNode, KanbanItemDto>();
        _ = CreateMap<PrjWbsDependency, WbsDependencyDto>();
        _ = CreateMap<PrjResource, PersonResourceDto>();
        _ = CreateMap<PrjBudget, BudgetDto>()
            .ForMember(d => d.Categories, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.Versions, o => o.Ignore())
            .ForMember(d => d.CategoryReport, o => o.Ignore());
        _ = CreateMap<PrjBudgetLine, BudgetLineDto>();
        _ = CreateMap<PrjBudgetVersion, BudgetVersionDto>();
        _ = CreateMap<PrjCostEntry, CostEntryDto>().ForMember(d => d.Allocations, o => o.Ignore());
        _ = CreateMap<PrjCostAllocation, CostAllocationDto>();
        _ = CreateMap<PrjChangeOrder, ChangeOrderDto>().ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<PrjChangeOrderLine, ChangeOrderLineDto>();
        _ = CreateMap<PrjFinancialSummary, FinancialSummaryDto>();
    }
}
