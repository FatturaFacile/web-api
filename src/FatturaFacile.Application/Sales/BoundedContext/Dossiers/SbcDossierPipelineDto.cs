// <copyright file="SbcDossierPipelineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.BoundedContext.Dossiers;

/// <summary>
/// The commercial pipeline of one customer dossier: counts and totals of everything linked to it.
/// </summary>
/// <param name="OpportunitiesCount">The number of opportunities.</param>
/// <param name="WeightedPipelineTotal">The weighted amount of the opportunities.</param>
/// <param name="QuotesCount">The number of quotes.</param>
/// <param name="OrdersCount">The number of framework and sales orders.</param>
/// <param name="ActiveMrr">The monthly recurring revenue of the subscriptions.</param>
/// <param name="InvoicesAndDdtsCount">The number of DDT, invoice and credit note documents.</param>
/// <param name="PortalPaymentsTotal">The total of the online payments made in the portal.</param>
/// <param name="TendersCount">The number of tenders.</param>
/// <param name="GdoRebatesAccrued">The rebates provisioned for the GDO agreements.</param>
/// <param name="ReverseReturnsCount">The number of reverse logistics returns.</param>
/// <param name="AvgNpsScore">The average NPS score of the surveys.</param>
public sealed record SbcDossierPipelineDto(
    int OpportunitiesCount,
    decimal WeightedPipelineTotal,
    int QuotesCount,
    int OrdersCount,
    decimal ActiveMrr,
    int InvoicesAndDdtsCount,
    decimal PortalPaymentsTotal,
    int TendersCount,
    decimal GdoRebatesAccrued,
    int ReverseReturnsCount,
    decimal AvgNpsScore);
