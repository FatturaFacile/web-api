// <copyright file="PrivacyComplianceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Privacy.Compliance.Breaches;
using FatturaFacile.Application.Privacy.Compliance.Requests;
using FatturaFacile.Application.Privacy.Compliance.Retention;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Privacy.Compliance;

/// <summary>
/// Registration of the privacy compliance services (the MediatR handlers and the validators are discovered by assembly scanning).
/// </summary>
public static class PrivacyComplianceRegistration
{
    /// <summary>
    /// Registers the breach, data subject request, erasure, export and retention services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddPrivacyCompliance(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<PrivacyBreachAssembler>();
        _ = services.AddScoped<PrivacyBreachOperator>();
        _ = services.AddScoped<PrivacyRequestAssembler>();
        _ = services.AddScoped<PrivacyRequestOperator>();
        _ = services.AddScoped<PrivacyRequestEvents>();
        _ = services.AddScoped<PrivacySubjectResolver>();
        _ = services.AddScoped<SensitiveAccessLogger>();
        _ = services.AddScoped<ContactLinkedRecordCounter>();
        _ = services.AddScoped<PrivacyErasureService>();
        _ = services.AddScoped<PrivacyDossierBuilder>();
        _ = services.AddScoped<PersonalDataTables>();
        _ = services.AddScoped<PrivacyRetentionPolicyWriter>();
        _ = services.AddScoped<PrivacyRetentionRunner>();
        return services;
    }
}
