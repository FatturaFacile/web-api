// <copyright file="GetCustomerDossierSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext.Dossiers;

/// <summary>
/// Handles <see cref="GetCustomerDossierSummaryQuery"/> (Laravel "GetCustomer360SummaryHandler"): the dossier with its subsidiaries
/// and the counts and totals of the opportunities, quotes, orders, subscriptions, documents, portal payments, tenders, GDO rebates,
/// returns and surveys that point at it.
/// </summary>
/// <param name="dossiers">The dossier repository.</param>
/// <param name="figures">The figure source.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCustomerDossierSummaryQueryHandler(IRepository<SbcCustomerDossier> dossiers, ISbcFigures figures, IMapper mapper)
    : IRequestHandler<GetCustomerDossierSummaryQuery, SbcCustomerDossierSummaryDto>
{
    /// <inheritdoc/>
    public Task<SbcCustomerDossierSummaryDto> Handle(GetCustomerDossierSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SbcCustomerDossierSummaryDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var dossier = await dossiers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SbcCustomerDossier), id);
        var subsidiaries = await dossiers.ListAsync(d => d.ParentDossierId == id, cancellationToken).ConfigureAwait(false);
        var pipeline = new SbcDossierPipelineDto(
            await figures.CountAsync<SbcOpportunityForecast>(o => o.DossierId == id, cancellationToken).ConfigureAwait(false),
            await figures.SumAsync<SbcOpportunityForecast>(o => o.DossierId == id, o => o.WeightedAmount, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync<SbcCpqQuote>(q => q.DossierId == id, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync<SbcFrameworkOrder>(o => o.DossierId == id, cancellationToken).ConfigureAwait(false),
            await figures.SumAsync<SbcRecurringSubscription>(s => s.DossierId == id, s => s.MrrAmount, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync<SbcDdtInvoice>(d => d.DossierId == id, cancellationToken).ConfigureAwait(false),
            await figures.SumAsync<SbcPortalTransaction>(t => t.DossierId == id && t.TransactionType == "online_payment", t => t.Amount, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync<SbcPublicPrivateTender>(t => t.DossierId == id, cancellationToken).ConfigureAwait(false),
            await figures.SumAsync<SbcGdoRebateAgreement>(g => g.DossierId == id, g => g.TotalProvisionedAccrual, cancellationToken).ConfigureAwait(false),
            await figures.CountAsync<SbcReverseLogisticsReturn>(r => r.DossierId == id, cancellationToken).ConfigureAwait(false),
            await figures.AverageAsync<SbcPostDeliverySurvey>(s => s.DossierId == id, s => s.NpsScore, cancellationToken).ConfigureAwait(false));
        var detail = mapper.Map<SbcCustomerDossierDto>(dossier) with { Subsidiaries = mapper.Map<IReadOnlyList<SbcCustomerDossierDto>>(subsidiaries) };
        return new SbcCustomerDossierSummaryDto(detail, pipeline);
    }
}
