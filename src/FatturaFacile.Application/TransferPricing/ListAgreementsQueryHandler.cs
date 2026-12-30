// <copyright file="ListAgreementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="ListAgreementsQuery"/>.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="views">The agreement views.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAgreementsQueryHandler(IRepository<TransferPricingAgreement> agreements, IGridQuery gridQuery, AgreementViews views, IMapper mapper)
    : IRequestHandler<ListAgreementsQuery, GridResult<AgreementDto>>
{
    private static readonly GridColumnMap<TransferPricingAgreement> Columns = new GridColumnMap<TransferPricingAgreement>()
        .Add("contract_code", a => a.ContractCode)
        .Add("title", a => a.Title)
        .Add("service_category", a => a.ServiceCategory)
        .Add("status", a => a.Status)
        .Add("effective_from", a => a.EffectiveFrom);

    /// <inheritdoc/>
    public Task<GridResult<AgreementDto>> Handle(ListAgreementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AgreementDto>> HandleCoreAsync(ListAgreementsQuery request, CancellationToken cancellationToken)
    {
        var query = agreements.Query();
        if (request.Status is { } status)
        {
            query = query.Where(a => a.Status == status);
        }

        if (request.ServiceCategory is { } category)
        {
            query = query.Where(a => a.ServiceCategory == category);
        }

        if (request.RecipientTenantId is { } recipient)
        {
            query = query.Where(a => a.RecipientTenantId == recipient);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL lower(): a StringComparison cannot be translated by either provider.
            var term = request.Search.Trim().ToLower();
            query = query.Where(a => a.ContractCode.ToLower().Contains(term) || a.Title.ToLower().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderBy(a => a.ContractCode),
            Columns,
            request.Grid,
            q => q,
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return GridResult.FromValues<AgreementDto>(result.Values!);
        }

        // Mapped in memory: the JSON columns cannot be projected in the database.
        var items = await views.WithNamesAsync(mapper.Map<IReadOnlyList<AgreementDto>>(page.Items), cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<AgreementDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
