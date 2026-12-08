// <copyright file="ItalianVatRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat.Annual;
using FatturaFacile.Application.ItalianVat.Cu;
using FatturaFacile.Application.ItalianVat.Deduction;
using FatturaFacile.Application.ItalianVat.F24;
using FatturaFacile.Application.ItalianVat.Lipe;
using FatturaFacile.Application.ItalianVat.Plafond;
using FatturaFacile.Application.ItalianVat.Prints;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.ItalianVat.Sections;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ItalianVat;

/// <summary>
/// Registers the services of the Italian VAT API (the handlers and validators of the "ItalianVat" namespaces are found by the
/// MediatR and FluentValidation scans). The persistence and rendering ports are registered by the infrastructure layer.
/// </summary>
public static class ItalianVatRegistration
{
    /// <summary>
    /// Registers the Italian VAT services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddItalianVat(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ItalianVatSectionProvider>();
        _ = services.AddScoped<ItalianVatNumbering>();
        _ = services.AddScoped<ItalianVatRegisterRecorder>();
        _ = services.AddScoped<ItalianVatProRataProvider>();
        _ = services.AddScoped<ItalianVatPrintReader>();
        _ = services.AddScoped<ItalianVatErarioAccount>();
        _ = services.AddScoped<ItalianVatLipeReconciler>();
        _ = services.AddScoped<ItalianVatLipeStore>();
        _ = services.AddScoped<ItalianVatAnnualService>();
        _ = services.AddScoped<ItalianVatAnnualSummaryBuilder>();
        _ = services.AddScoped<ItalianVatPlafondGuard>();
        _ = services.AddScoped<ItalianVatExporterPlafondService>();
        _ = services.AddScoped<ItalianVatCuReader>();
        _ = services.AddScoped<ItalianVatCuSenderReader>();
        _ = services.AddScoped<ItalianVatF24Reader>();
        return services;
    }
}
