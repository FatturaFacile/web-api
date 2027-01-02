// <copyright file="SupplierPortalRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Registers the services of the supplier portal.</summary>
public static class SupplierPortalRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddSupplierPortals(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<SupplierActivityRecorder>();
        _ = services.AddScoped<SupplierPortalCodes>();
        _ = services.AddScoped<SupplierInvoiceStore>();
        _ = services.AddScoped<SupplierPortalSessions>();
        _ = services.AddScoped<SupplierPortalAccessLinks>();
        _ = services.AddScoped<SupplierPortalAuthStore>();
        _ = services.AddScoped<SupplierOnboardingReader>();
        _ = services.AddScoped<SupplierPortalContext>();
        _ = services.AddScoped<SupplierDocumentIntake>();
        _ = services.AddScoped<SupplierSelfServiceStore>();
        _ = services.AddScoped<SupplierQualificationStore>();
        _ = services.AddScoped<SupplierRiskEvaluator>();
        _ = services.AddScoped<SupplierApprovalGate>();
        _ = services.AddScoped<SupplierPortalGate>();
        _ = services.AddScoped<SupplierBankChangeStore>();
        _ = services.AddScoped<SupplierBankChangeDesk>();
        _ = services.AddScoped<SupplierBankChangeAnnouncer>();
        _ = services.AddScoped<SupplierComplianceStore>();
        _ = services.AddScoped<SupplierDossierBuilder>();
        _ = services.AddScoped<SupplierDossierGate>();
        _ = services.AddScoped<VendorRatingStore>();
        _ = services.AddScoped<VendorRatingSources>();
        _ = services.AddScoped<VendorRatingEngine>();
        _ = services.AddScoped<VendorRatingAnnouncer>();
        _ = services.AddScoped<VendorRatingRecorder>();
        _ = services.AddScoped<VendorRatingHints>();
        _ = services.AddScoped<SupplierRfqRecords>();
        _ = services.AddScoped<OwnRfqDesk>();
        _ = services.AddScoped<OrderCollaborationStore>();
        _ = services.AddScoped<ChangeProposalReader>();
        _ = services.AddScoped<OrderProposalAnnouncer>();
        _ = services.AddScoped<OwnOrderDesk>();
        _ = services.AddScoped<PurchaseOrderAmendment>();
        _ = services.AddScoped<AsnStore>();
        _ = services.AddScoped<AsnQuantityCalculator>();
        _ = services.AddScoped<AsnWriter>();
        _ = services.AddScoped<AsnReader>();
        _ = services.AddScoped<AsnReceivingDesk>();
        _ = services.AddScoped<AsnReceiptFollower>();
        _ = services.AddScoped<AsnReceiptRecords>();
        _ = services.AddScoped<AsnWorkshop>();
        _ = services.AddScoped<AsnDocuments>();
        _ = services.AddScoped<AsnAnnouncer>();
        _ = services.AddScoped<SelfBilling.SelfBillingStore>();
        _ = services.AddScoped<SelfBilling.SelfBillingHistory>();
        _ = services.AddScoped<SelfBilling.SelfBillingParties>();
        _ = services.AddScoped<SelfBilling.SelfBillingSources>();
        _ = services.AddScoped<SelfBilling.SelfBillingRenderer>();
        _ = services.AddScoped<SelfBilling.SelfBillingFiles>();
        _ = services.AddScoped<SelfBilling.SelfBillingAgreements>();
        _ = services.AddScoped<SelfBilling.SelfBillingRunWorkshop>();
        _ = services.AddScoped<SelfBilling.SelfBillingRuns>();
        return services;
    }
}
