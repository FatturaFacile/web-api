// <copyright file="ReturnsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.AdvanceReplacements;
using FatturaFacile.Application.Returns.Claims;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CreditNotes;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Returns.Grading;
using FatturaFacile.Application.Returns.Rmas;
using FatturaFacile.Application.Returns.Settings;
using FatturaFacile.Application.Returns.SupplierReturns;
using FatturaFacile.Application.Returns.Warranties;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Returns;

/// <summary>
/// Registers the services of the returns module.
/// </summary>
public static class ReturnsRegistration
{
    /// <summary>
    /// Adds the settings, warranty, customer return, return authorisation, credit note, supplier return, warranty claim, advance replacement and grading services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, to chain the calls.</returns>
    public static IServiceCollection AddReturns(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ReturnsSettingsProvider>();
        _ = services.AddScoped<ReturnsSettingsReader>();
        _ = services.AddScoped<WarrantyAssembler>();
        _ = services.AddScoped<ReturnsNumbering>();
        _ = services.AddScoped<ReturnsApprovalAccess>();
        _ = services.AddScoped<IReasonCodeUsage, CustomerReturnReasonUsage>();
        _ = services.AddScoped<IReasonCodeUsage, RmaReasonUsage>();
        _ = services.AddScoped<CustomerReturnAssembler>();
        _ = services.AddScoped<CustomerReturnReader>();
        _ = services.AddScoped<ReturnEligibilityEvaluator>();
        _ = services.AddScoped<CreditNoteChecker>();
        _ = services.AddScoped<RmaNumbering>();
        _ = services.AddScoped<RmaReturnedQuantities>();
        _ = services.AddScoped<RmaPreparer>();
        _ = services.AddScoped<RmaAssembler>();
        _ = services.AddScoped<RmaReader>();
        _ = services.AddScoped<RmaStockBooker>();
        _ = services.AddScoped<IReasonCodeUsage, SupplierReturnReasonUsage>();
        _ = services.AddScoped<SupplierReturnNumbering>();
        _ = services.AddScoped<SupplierReturnLinePreparer>();
        _ = services.AddScoped<SupplierReturnWriter>();
        _ = services.AddScoped<SupplierReturnAssembler>();
        _ = services.AddScoped<SupplierReturnReader>();
        _ = services.AddScoped<WarrantyClaimNumbering>();
        _ = services.AddScoped<WarrantyClaimAssembler>();
        _ = services.AddScoped<WarrantyClaimReader>();
        _ = services.AddScoped<AdvanceReplacementNumbering>();
        _ = services.AddScoped<AdvanceReplacementAssembler>();
        _ = services.AddScoped<AdvanceReplacementReader>();
        _ = services.AddScoped<AdvanceReplacementBiller>();
        _ = services.AddScoped<GradingNumbering>();
        _ = services.AddScoped<GradingAssembler>();
        _ = services.AddScoped<BStockProvisioner>();
        return services;
    }
}
