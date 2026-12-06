// <copyright file="GetSalesBoundedContextOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Sales.BoundedContext;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext.Overview;

/// <summary>
/// Handles <see cref="GetSalesBoundedContextOverviewQuery"/> (Laravel "GetOmnichannelPipelineOverviewHandler"): counts and sums
/// the records of the active tenant.
/// </summary>
/// <param name="figures">The figure source.</param>
public sealed class GetSalesBoundedContextOverviewQueryHandler(ISbcFigures figures) : IRequestHandler<GetSalesBoundedContextOverviewQuery, SbcOverviewDto>
{
    /// <inheritdoc/>
    public Task<SbcOverviewDto> Handle(GetSalesBoundedContextOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static Expression<Func<T, bool>> All<T>() => _ => true;

    private async Task<SbcOverviewDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        return new SbcOverviewDto(
            await figures.CountAsync(All<SbcCustomerDossier>(), cancellationToken).ConfigureAwait(false),
            await figures.CountAsync(All<SbcOmnichannelLead>(), cancellationToken).ConfigureAwait(false),
            await figures.SumAsync(All<SbcOpportunityForecast>(), o => o.WeightedAmount, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync<SbcCpqQuote>(q => q.SignatureStatus == SbcCpqQuote.SignatureSigned, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync<SbcFrameworkOrder>(o => o.OrderKind == "framework_agreement", cancellationToken).ConfigureAwait(false),
            await figures.CountAsync<SbcPricingGuardrail>(g => g.ApprovalStatus == "pending_manager_approval", cancellationToken).ConfigureAwait(false),
            await figures.SumAsync(All<SbcRecurringSubscription>(), s => s.MrrAmount, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync(All<SbcDdtInvoice>(), cancellationToken).ConfigureAwait(false),
            await figures.SumAsync(All<SbcCommissionStatement>(), c => c.NetPayableAmount, cancellationToken).ConfigureAwait(false),
            await figures.SumAsync<SbcPortalTransaction>(t => t.TransactionType == "online_payment", t => t.Amount, cancellationToken).ConfigureAwait(false),
            await figures.SumAsync(All<SbcMarketingCampaign>(), c => c.AttributedRevenue, cancellationToken).ConfigureAwait(false),
            await figures.SumAsync(All<SbcPublicPrivateTender>(), t => t.BidAmount, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync(All<SbcCpqConfiguration>(), cancellationToken).ConfigureAwait(false),
            await figures.SumAsync(All<SbcGdoRebateAgreement>(), g => g.TotalProvisionedAccrual, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync(All<SbcReverseLogisticsReturn>(), cancellationToken).ConfigureAwait(false),
            await figures.CountAsync(All<SbcVanSellingRoute>(), cancellationToken).ConfigureAwait(false),
            await figures.SumAsync(All<SbcFranchisingAffiliate>(), a => a.TotalFeeInvoiceable, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync<SbcPostDeliverySurvey>(s => s.DetractorRecoveryAlertTriggered, cancellationToken).ConfigureAwait(false),
            await figures.SumAsync(All<SbcCorporateWelfareConvention>(), c => c.EmployerWelfareQuotaAmount, cancellationToken).ConfigureAwait(false));
    }
}
