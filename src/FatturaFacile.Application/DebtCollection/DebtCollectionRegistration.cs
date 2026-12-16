// <copyright file="DebtCollectionRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Batches;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Dispatch;
using FatturaFacile.Application.DebtCollection.Dossiers;
using FatturaFacile.Application.DebtCollection.Exclusions;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.DebtCollection.PaymentPlans;
using FatturaFacile.Application.DebtCollection.Policies;
using FatturaFacile.Application.DebtCollection.Proposals;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.DebtCollection;

/// <summary>Registers the services of the dunning and debt collection module.</summary>
public static class DebtCollectionRegistration
{
    /// <summary>Adds the dunning services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddDebtCollection(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<DefaultPolicyProvisioner>();
        _ = services.AddScoped<PolicyResolver>();
        _ = services.AddScoped<InterestRateResolver>();
        _ = services.AddScoped<DebtJurisdictionResolver>();
        _ = services.AddScoped<PolicyReader>();
        _ = services.AddScoped<PolicyWriter>();
        _ = services.AddScoped<TemplateResolver>();
        _ = services.AddScoped<NoticeNumbering>();
        _ = services.AddScoped<DunningCompany>();
        _ = services.AddScoped<DunningHistory>();
        _ = services.AddScoped<NoticeInterestLedger>();
        services.TryAddScoped<IPostedInterestSource>(provider => provider.GetRequiredService<NoticeInterestLedger>());
        services.TryAddScoped<IDunningHoldSource, RegisteredDunningHolds>();
        _ = services.AddScoped<CustomerNameLookup>();
        _ = services.AddScoped<ExclusionReader>();
        _ = services.AddScoped<PaymentPlanReader>();
        _ = services.AddScoped<DunningDossierReader>();
        _ = services.AddScoped<DunningCreditor>();
        _ = services.AddScoped<EnforcementOfficeFinder>();
        _ = services.AddScoped<OverdueSelector>();
        _ = services.AddScoped<DossierClaimBuilder>();
        _ = services.AddScoped<DossierNumbering>();
        _ = services.AddScoped<DossierPartyResolver>();
        _ = services.AddScoped<DossierNoticeFinder>();
        _ = services.AddScoped<DossierCaseUpdater>();
        _ = services.AddScoped<DossierStore>();
        _ = services.AddScoped<DossierWriter>();
        _ = services.AddScoped<DossierRenderer>();
        _ = services.AddScoped<DossierFiles>();
        _ = services.AddScoped<ProposalDataLoader>();
        _ = services.AddScoped<ProposalBuilder>();
        _ = services.AddScoped<NoticeComposer>();
        _ = services.AddScoped<DunningCaseTracker>();
        _ = services.AddScoped<NoticeStore>();
        _ = services.AddScoped<NoticeWriter>();
        _ = services.AddScoped<NoticeReader>();
        _ = services.AddScoped<NoticePdfRenderer>();
        _ = services.AddScoped<PecReceiptRecorder>();
        _ = services.AddScoped<NoticeDispatcher>();
        _ = services.AddScoped<BatchDispatcher>();
        _ = services.AddScoped<BatchReader>();
        return services;
    }
}
