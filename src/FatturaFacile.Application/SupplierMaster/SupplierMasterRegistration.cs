// <copyright file="SupplierMasterRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Registers the services of the supplier master.</summary>
public static class SupplierMasterRegistration
{
    /// <summary>Adds the supplier master; the payment gate replaces the open default.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddSupplierMaster(this IServiceCollection services)
    {
        _ = services.AddScoped<SupplierRatingPolicy>();
        _ = services.AddScoped<SupplierVault>();
        _ = services.AddScoped<SupplierComplianceEvaluator>();
        _ = services.AddScoped<SupplierComplianceAudit>();
        _ = services.AddScoped<SupplierPurchaseGate>();
        _ = services.AddScoped<ISupplierComplianceGate, SupplierPaymentComplianceGate>();
        _ = services.AddScoped<SupplierMasterAccess>();
        _ = services.AddScoped<VendorDeliveryReader>();
        _ = services.AddScoped<VendorNcrReader>();
        _ = services.AddScoped<VendorRatingService>();
        _ = services.AddScoped<SupplierRegistry>();
        _ = services.AddScoped<OnboardingPresenter>();
        return services;
    }
}
