// <copyright file="ListCrmMdfFundsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="ListCrmMdfFundsQuery"/>.</summary>
/// <param name="funds">The funds.</param>
/// <param name="claims">The claims.</param>
/// <param name="partners">The partners.</param>
public sealed class ListCrmMdfFundsQueryHandler(IRepository<CrmMdfFund> funds, IRepository<CrmMdfClaim> claims, IRepository<CrmPartner> partners)
    : IRequestHandler<ListCrmMdfFundsQuery, IReadOnlyList<CrmMdfFundDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmMdfFundDto>> Handle(ListCrmMdfFundsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(CrmMdfFund fund, ListCrmMdfFundsQuery request)
    {
        var identified = (request.Id is null || fund.Id == request.Id) && (request.PartnerId is null || fund.PartnerId == request.PartnerId);
        return identified && (request.FiscalYear is null || fund.FiscalYear == request.FiscalYear);
    }

    private async Task<IReadOnlyList<CrmMdfFundDto>> HandleCoreAsync(ListCrmMdfFundsQuery request, CancellationToken cancellationToken)
    {
        var rows = await funds.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var wanted = rows
            .Where(f => Matches(f, request))
            .OrderByDescending(f => f.FiscalYear)
            .ThenBy(f => f.Id)
            .ToList();
        if (request.Id is { } id && wanted.Count == 0)
        {
            throw EntityNotFoundException.For(nameof(CrmMdfFund), id);
        }

        var ids = wanted.ConvertAll(f => f.Id);
        var own = (await claims.ListAsync(c => ids.Contains(c.FundId), cancellationToken).ConfigureAwait(false)).ToLookup(c => c.FundId);
        var byId = (await partners.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return [.. wanted.Select(f => CrmMdfFundDto.From(f, [.. own[f.Id]], byId.GetValueOrDefault(f.PartnerId)))];
    }
}
