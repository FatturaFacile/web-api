// <copyright file="ChildcareRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Childcare;

/// <summary>Registers the services of the childcare module.</summary>
public static class ChildcareRegistration
{
    /// <summary>Adds the childcare services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddChildcare(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<ChildcareOptions>();
        _ = services.AddScoped<ChildcareAccessGate>();
        _ = services.AddScoped<ChildcareChildPresenter>();
        _ = services.AddScoped<ChildcareChildWriter>();
        _ = services.AddScoped<ChildcareDayReader>();
        _ = services.AddScoped<ChildcareAttendancePresenter>();
        _ = services.AddScoped<ChildcareNotePresenter>();
        _ = services.AddScoped<ChildcareDocumentFiles>();
        _ = services.AddScoped<ChildcareBillingStores>();
        _ = services.AddScoped<ChildcareMonthlyBiller>();
        _ = services.AddScoped<ChildcareFamilyAccess>();
        _ = services.AddScoped<ChildcareDailyReportBuilder>();
        return services;
    }
}
