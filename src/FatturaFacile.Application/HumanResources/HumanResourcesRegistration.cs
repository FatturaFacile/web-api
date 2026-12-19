// <copyright file="HumanResourcesRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Analytics;
using FatturaFacile.Application.HumanResources.ChangeRequests;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Contracts;
using FatturaFacile.Application.HumanResources.CrossBorder;
using FatturaFacile.Application.HumanResources.Deliveries;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Application.HumanResources.Goals;
using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Application.HumanResources.Lifecycle;
using FatturaFacile.Application.HumanResources.MasterData;
using FatturaFacile.Application.HumanResources.Offboarding;
using FatturaFacile.Application.HumanResources.Organization;
using FatturaFacile.Application.HumanResources.Payslips;
using FatturaFacile.Application.HumanResources.Reconciliation;
using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Application.HumanResources.Shifts;
using FatturaFacile.Application.HumanResources.TimeBank;
using FatturaFacile.Application.HumanResources.TimeClockDetails;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.HumanResources.Timesheets;
using FatturaFacile.Application.HumanResources.WorkingTime;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.HumanResources;

/// <summary>Registers the services of the human resources module.</summary>
public static class HumanResourcesRegistration
{
    /// <summary>Adds the human resources services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddHumanResources(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<HrAudit>();
        _ = services.AddScoped<HrReferences>();
        _ = services.AddScoped<EmployeeValidation>();
        _ = services.AddScoped<OrganizationRules>();
        _ = services.AddScoped<EmployeeLifecycleRecorder>();
        _ = services.AddScoped<LifecycleValidation>();
        _ = services.AddScoped<ContractReferences>();
        _ = services.AddScoped<ContractAccess>();
        _ = services.AddScoped<MasterDataAccess>();
        _ = services.AddScoped<DocumentAccess>();
        _ = services.AddScoped<ContractSuccession>();
        _ = services.AddScoped<DossierViewerResolver>();
        _ = services.AddScoped<DossierAccess>();
        _ = services.AddScoped<DossierRecorder>();
        _ = services.AddScoped<DossierWriter>();
        _ = services.AddScoped<DossierLookups>();
        _ = services.AddScoped<PermitProfileViews>();
        _ = services.AddScoped<PayslipAccess>();
        _ = services.AddScoped<PayslipPublisher>();
        _ = services.AddScoped<DeliveryAccess>();
        _ = services.AddScoped<ChangeRequestViews>();
        _ = services.AddScoped<OwnEmployee>();
        _ = services.AddScoped<LeaveAccrualPolicyWriter>();
        _ = services.AddScoped<LeaveBook>();
        _ = services.AddScoped<LeaveViews>();
        _ = services.AddScoped<TimeActors>();
        _ = services.AddScoped<TimePeriods>();
        _ = services.AddScoped<TimeHistory>();
        _ = services.AddScoped<TimeRecorder>();
        _ = services.AddScoped<TimeViews>();
        _ = services.AddScoped<TimeNames>();
        _ = services.AddScoped<TimeHolidayCalendar>();
        _ = services.AddScoped<TimeAbsences>();
        _ = services.AddScoped<TimeReportCalculator>();
        _ = services.AddScoped<WorkLocationSummary>();
        _ = services.AddScoped<TimesheetViews>();
        _ = services.AddScoped<MealBooker>();
        _ = services.AddScoped<OvertimeRuleWriter>();
        _ = services.AddScoped<OvertimeCalculator>();
        _ = services.AddScoped<NightWorkCompensation>();
        _ = services.AddScoped<PayrollTimeTransfer>();
        _ = services.AddScoped<TimeClosingAudit>();
        _ = services.AddScoped<TimeBankBook>();
        _ = services.AddScoped<ReconciliationSources>();
        _ = services.AddScoped<PayrollReconciliationChecker>();
        _ = services.AddScoped<ReconciliationExporter>();
        _ = services.AddScoped<ShiftReferences>();
        _ = services.AddScoped<ShiftTypeWriter>();
        _ = services.AddScoped<ShiftWriter>();
        _ = services.AddScoped<ShiftPlanSources>();
        _ = services.AddScoped<ShiftPlanner>();
        _ = services.AddScoped<ShiftRuleChecker>();
        _ = services.AddScoped<ShiftCalendar>();
        _ = services.AddScoped<GoalReferences>();
        _ = services.AddScoped<GoalCycleGuard>();
        _ = services.AddScoped<GoalHierarchy>();
        _ = services.AddScoped<GoalProgressBook>();
        _ = services.AddScoped<OffboardingEmployees>();
        _ = services.AddScoped<OffboardingChecklistReader>();
        _ = services.AddScoped<OffboardingTaskBook>();
        _ = services.AddScoped<OffboardingTaskPlanner>();
        _ = services.AddScoped<HrAnalyticsRoster>();
        _ = services.AddScoped<RecruitingPipeline>();
        _ = services.AddScoped<RecruitingVacancy>();
        _ = services.AddScoped<CandidateIntake>();
        _ = services.AddScoped<CandidateStages>();
        _ = services.AddScoped<CandidateLoader>();
        _ = services.AddScoped<CandidateFinder>();
        _ = services.AddScoped<RecruitingOnboarding>();
        _ = services.AddScoped<CareersTenantResolver>();
        _ = services.AddScoped<JobOpeningLoader>();
        _ = services.AddScoped<JobFeedBuilder>();
        _ = services.AddScoped<RecruitingConfigurationReader>();
        _ = services.AddScoped<JobApplicationDecider>();
        return services;
    }
}
