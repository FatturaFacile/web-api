// <copyright file="ReplaceExchangeRatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ReplaceExchangeRatesCommand"/>.</summary>
/// <param name="rates">The rates.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="views">The views.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReplaceExchangeRatesCommandHandler(IRepository<PerimeterExchangeRate> rates, IRepository<OwnershipNode> nodes, PerimeterViews views, PerimeterAuditor auditor, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<ReplaceExchangeRatesCommand, IReadOnlyList<ExchangeRateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ExchangeRateDto>> Handle(ReplaceExchangeRatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ExchangeRateDto>> HandleCoreAsync(ReplaceExchangeRatesCommand request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireOpenAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var inputs = request.Rates!;
        var known = (await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false)).Select(n => n.Id).ToHashSet();
        if (inputs.Any(r => r.NodeId is { } id && !known.Contains(id)))
        {
            throw GroupConsolidationErrors.NodeNotFound();
        }

        foreach (var old in await rates.ListAsync(r => r.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false))
        {
            rates.Remove(old);
        }

        List<PerimeterExchangeRate> added = [];
        foreach (var input in inputs)
        {
            var rate = new PerimeterExchangeRate
            {
                PerimeterId = perimeter.Id,
                NodeId = input.NodeId,
                Currency = input.Currency!,
                RateType = input.RateType!,
                Rate = input.Rate!.Value,
                RateDate = input.RateDate,
            };
            await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
            added.Add(rate);
        }

        PerimeterViews.Invalidate(perimeter);
        await auditor.RecordAsync(perimeter.Id, "rates_saved", new { count = added.Count }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<ExchangeRateDto>>(added);
    }
}
