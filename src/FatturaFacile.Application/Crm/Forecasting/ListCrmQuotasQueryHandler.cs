// <copyright file="ListCrmQuotasQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Handles <see cref="ListCrmQuotasQuery"/>.</summary>
/// <param name="quotas">The quotas.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListCrmQuotasQueryHandler(IRepository<CrmSalesQuota> quotas, CrmQuotaPresenter presenter)
    : IRequestHandler<ListCrmQuotasQuery, IReadOnlyList<CrmQuotaDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmQuotaDto>> Handle(ListCrmQuotasQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmQuotaDto>> HandleCoreAsync(ListCrmQuotasQuery request, CancellationToken cancellationToken)
    {
        var (id, user) = (request.Id, request.UserId);
        var found = await quotas.ListAsync(q => (id == null || q.Id == id) && (user == null || q.UserId == user), cancellationToken).ConfigureAwait(false);
        if (id is { } key && found.Count == 0)
        {
            throw EntityNotFoundException.For(nameof(CrmSalesQuota), key);
        }

        var result = new List<CrmQuotaDto>();
        foreach (var quota in found.OrderByDescending(q => q.PeriodStart))
        {
            result.Add(await presenter.PresentAsync(quota, cancellationToken).ConfigureAwait(false));
        }

        return result;
    }
}
