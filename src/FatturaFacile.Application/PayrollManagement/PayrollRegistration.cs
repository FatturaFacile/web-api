// <copyright file="PayrollRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Registers the services of the payroll module.</summary>
public static class PayrollRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddPayrollModule(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<IFrontierRulesProvider, StatutoryFrontierRulesProvider>();
        _ = services.AddScoped<PayrollEmployees>();
        _ = services.AddScoped<FrontierProfiles>();
        _ = services.AddScoped<FrontierPayslips>();
        _ = services.AddScoped<FrontierTelework>();
        _ = services.AddScoped<FrontierStatements>();
        _ = services.AddScoped<FrontierLabels>();
        _ = services.AddScoped<FrontierCertificates>();
        _ = services.AddScoped<FrontierAttestations>();
        _ = services.AddScoped<FrontierStatementDocuments>();
        _ = services.AddScoped<FrontierWorkLogs>();
        _ = services.AddScoped<FrontierTeleworkPlanner>();
        _ = services.AddScoped<PayrollAbsenceWriter>();
        _ = services.AddScoped<PayrollEmployeeChildWriter>();
        _ = services.AddScoped<FrontierCompensation>();
        _ = services.AddScoped<PayrollAgreements>();
        _ = services.AddScoped<ChildAllowances>();
        _ = services.AddScoped<PermitAudit>();
        _ = services.AddScoped<SalaryDeclarations>();
        _ = services.AddScoped<ConstructionHours>();
        _ = services.AddScoped<PayrollFilings>();
        _ = services.AddScoped<PayrollInputWriter>();
        _ = services.AddScoped<PayrollPayslipPresenter>();
        _ = services.AddScoped<PayslipLabels>();
        _ = services.AddScoped<PayslipDocuments>();
        _ = services.AddScoped<PayrollRuns>();
        _ = services.AddScoped<PayrollMonthBases>();
        _ = services.AddScoped<PayrollRunPresenter>();
        _ = services.AddScoped<PayrollSimulations>();
        _ = services.AddScoped<PayrollCertificateLabels>();
        _ = services.AddScoped<ShortTimeClaims>();
        _ = services.AddScoped<WithholdingStatements>();
        _ = services.AddScoped<SwissdecDeclarations>();
        _ = services.AddScoped<PayslipLinks>();
        return services;
    }
}
