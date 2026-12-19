// <copyright file="PayrollAgreementSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds the family allowance rates and the construction parameters of the payroll tests.</summary>
public static class PayrollAgreementSupport
{
    /// <summary>Adds a family allowance rate.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company, none for a shared row.</param>
    /// <param name="canton">The canton.</param>
    /// <param name="validFrom">The first day of validity.</param>
    /// <param name="child">The child allowance.</param>
    /// <param name="education">The education allowance.</param>
    /// <returns>A task.</returns>
    public static Task SeedRateAsync(this ApiFactory factory, Guid? tenantId, string canton, string validFrom, decimal child, decimal education)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = new PayrollFamilyAllowanceRate
            {
                Canton = canton,
                ValidFrom = DateOnly.ParseExact(validFrom, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                ChildAllowance = child,
                EducationAllowance = education,
            };
            row.AssignTenant(tenantId);
            _ = db.Set<PayrollFamilyAllowanceRate>().Add(row);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds the construction parameters of an agreement.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="code">The agreement code.</param>
    /// <param name="validFrom">The first day of validity.</param>
    /// <param name="annualHours">The annual hours.</param>
    /// <param name="startMonth">The first month of the accounting year.</param>
    /// <returns>A task.</returns>
    public static Task SeedConstructionParametersAsync(this ApiFactory factory, Guid tenantId, string code, string validFrom, decimal annualHours, int startMonth)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = new PayrollConstructionParameter
            {
                AgreementCode = code,
                ValidFrom = DateOnly.ParseExact(validFrom, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                AnnualHours = annualHours,
                AccountingYearStartMonth = startMonth,
            };
            row.AssignTenant(tenantId);
            _ = db.Set<PayrollConstructionParameter>().Add(row);
            return await db.SaveChangesAsync();
        });
    }
}
