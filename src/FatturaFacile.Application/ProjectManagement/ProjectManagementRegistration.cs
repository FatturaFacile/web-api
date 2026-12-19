// <copyright file="ProjectManagementRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Closing;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.ProjectManagement.Expenses;
using FatturaFacile.Application.ProjectManagement.Milestones;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Recognition;
using FatturaFacile.Application.ProjectManagement.Reports;
using FatturaFacile.Application.ProjectManagement.Retainer;
using FatturaFacile.Application.ProjectManagement.Schedule;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Application.ProjectManagement.Templates;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Application.ProjectManagement.Wbs;
using FatturaFacile.Application.ProjectManagement.Wip;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ProjectManagement;

/// <summary>Registers the services of the projects module.</summary>
public static class ProjectManagementRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddProjectManagement(this IServiceCollection services)
    {
        _ = services.AddScoped<PrjAccess>();
        _ = services.AddScoped<IProjectLookup, ProjectLookup>();
        _ = services.AddScoped<ProjectCommitments>();
        _ = services.AddScoped<PrjJournal>();
        _ = services.AddScoped<ProjectBook>();
        _ = services.AddScoped<ProjectRules>();
        _ = services.AddScoped<ProjectLifecycle>();
        _ = services.AddScoped<TaskBook>();
        _ = services.AddScoped<MilestoneBook>();
        _ = services.AddScoped<TaskNetwork>();
        _ = services.AddScoped<WbsBook>();
        _ = services.AddScoped<ProjectFactory>();
        _ = services.AddScoped<TemplateInstantiator>();
        _ = services.AddScoped<ProjectCosting>();
        _ = services.AddScoped<CostEntryReader>();
        _ = services.AddScoped<BudgetBook>();
        _ = services.AddScoped<ChangeOrderApplication>();
        _ = services.AddScoped<TimesheetStaff>();
        _ = services.AddScoped<TimesheetAccess>();
        _ = services.AddScoped<TimesheetRates>();
        _ = services.AddScoped<AttendanceReconciliation>();
        _ = services.AddScoped<WeeklyTimesheets>();
        _ = services.AddScoped<TimesheetDecisions>();
        _ = services.AddScoped<MatrixReader>();
        _ = services.AddScoped<TimeEntryBook>();
        _ = services.AddScoped<TimeEntryPricing>();
        _ = services.AddScoped<TimerBook>();
        _ = services.AddScoped<ExpenseReportAccess>();
        _ = services.AddScoped<ExpenseReportBook>();
        _ = services.AddScoped<ExpenseLines>();
        _ = services.AddScoped<ExpenseBooking>();
        _ = services.AddScoped<BudgetAtCompletionReader>();
        _ = services.AddScoped<LedgerRates>();
        _ = services.AddScoped<CostLedgerSync>();
        _ = services.AddScoped<EvmAlerts>();
        _ = services.AddScoped<FinancialSnapshots>();
        _ = services.AddScoped<OverheadAllocator>();
        _ = services.AddScoped<BillingBook>();
        _ = services.AddScoped<SalBook>();
        _ = services.AddScoped<BillingWording>();
        _ = services.AddScoped<BillingInvoicer>();
        _ = services.AddScoped<TimeAndMaterialsPlanner>();
        _ = services.AddScoped<TimeAndMaterialsBiller>();
        _ = services.AddScoped<ProjectInvoiceReader>();
        _ = services.AddScoped<BillingQueueReader>();
        _ = services.AddScoped<RetainerBook>();
        _ = services.AddScoped<ProjectLedgerPoster>();
        _ = services.AddScoped<RevenueRecognizer>();
        _ = services.AddScoped<WipRunner>();
        _ = services.AddScoped<ClosureWording>();
        _ = services.AddScoped<ProjectClosing>();
        _ = services.AddScoped<ProfitabilityReader>();
        return services;
    }
}
