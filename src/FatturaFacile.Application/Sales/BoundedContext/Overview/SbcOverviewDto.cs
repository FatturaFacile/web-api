// <copyright file="SbcOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.BoundedContext.Overview;

/// <summary>
/// The omnichannel pipeline overview of the active tenant: counts and totals of the sales bounded context.
/// </summary>
/// <param name="DossiersCount">The number of customer dossiers.</param>
/// <param name="LeadsCount">The number of leads.</param>
/// <param name="WeightedPipeline">The weighted amount of the opportunities.</param>
/// <param name="SignedQuotesCount">The number of signed quotes.</param>
/// <param name="FrameworkAgreementsCount">The number of framework agreements.</param>
/// <param name="GuardrailBreachesPending">The number of margin breaches waiting for a manager.</param>
/// <param name="ActiveMrr">The monthly recurring revenue of the subscriptions.</param>
/// <param name="DdtAndInvoicesCount">The number of DDT, invoice and credit note documents.</param>
/// <param name="CommissionsPayable">The net commissions payable to the agents.</param>
/// <param name="PortalSettledTotal">The total of the online payments settled through the portal.</param>
/// <param name="CampaignsAttributedRevenue">The revenue attributed to the marketing campaigns.</param>
/// <param name="TendersPipelineValue">The total of the tender bids.</param>
/// <param name="CpqConfigurationsCount">The number of technical CPQ configurations.</param>
/// <param name="GdoRebatesAccrued">The rebates provisioned for the GDO agreements.</param>
/// <param name="ReverseReturnsCount">The number of reverse logistics returns.</param>
/// <param name="VanRoutesReconciledCount">The number of reconciled van routes.</param>
/// <param name="FranchisingRoyaltiesTotal">The fees to invoice to the franchising affiliates.</param>
/// <param name="DetractorAlertsOpen">The number of detractor recovery alerts.</param>
/// <param name="WelfareEmployerQuotaTotal">The total of the employer welfare quotas.</param>
public sealed record SbcOverviewDto(
    int DossiersCount,
    int LeadsCount,
    decimal WeightedPipeline,
    int SignedQuotesCount,
    int FrameworkAgreementsCount,
    int GuardrailBreachesPending,
    decimal ActiveMrr,
    int DdtAndInvoicesCount,
    decimal CommissionsPayable,
    decimal PortalSettledTotal,
    decimal CampaignsAttributedRevenue,
    decimal TendersPipelineValue,
    int CpqConfigurationsCount,
    decimal GdoRebatesAccrued,
    int ReverseReturnsCount,
    int VanRoutesReconciledCount,
    decimal FranchisingRoyaltiesTotal,
    int DetractorAlertsOpen,
    decimal WelfareEmployerQuotaTotal);
