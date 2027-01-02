// <copyright file="ListCrmDiscountThresholdsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="ListCrmDiscountThresholdsQuery"/>.</summary>
/// <param name="thresholds">The thresholds.</param>
public sealed class ListCrmDiscountThresholdsQueryHandler(
    IRepository<CrmDiscountThreshold> thresholds)
    : IRequestHandler<ListCrmDiscountThresholdsQuery, IReadOnlyList<CrmDiscountThresholdDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmDiscountThresholdDto>> Handle(ListCrmDiscountThresholdsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmDiscountThresholdDto>> HandleCoreAsync(ListCrmDiscountThresholdsQuery request, CancellationToken cancellationToken)
    {
        var rows = await thresholds.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var wanted = rows.Where(t => request.Id is null || t.Id == request.Id).OrderBy(t => t.FromDiscountPercent).ToList();
        return request.Id is { } id && wanted.Count == 0
            ? throw EntityNotFoundException.For(nameof(CrmDiscountThreshold), id)
            : [.. wanted.Select(CrmDiscountThresholdDto.From)];
    }
}
