// <copyright file="StoreSafeHarbourRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.SafeHarbour;

/// <summary>Handles <see cref="StoreSafeHarbourRateCommand"/> (Laravel "SafeHarbourService::store").</summary>
/// <param name="rates">The safe harbour rates.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class StoreSafeHarbourRateCommandHandler(IRepository<FxSafeHarbourRate> rates, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<StoreSafeHarbourRateCommand, SafeHarbourRateDto>
{
    private const int RateDecimals = 4;

    /// <inheritdoc/>
    public Task<SafeHarbourRateDto> Handle(StoreSafeHarbourRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal? Rate(decimal? value) => value is { } rate ? Math.Round(rate, RateDecimals, MidpointRounding.AwayFromZero) : null;

    private async Task<SafeHarbourRateDto> HandleCoreAsync(StoreSafeHarbourRateCommand request, CancellationToken cancellationToken)
    {
        var year = request.FiscalYear.Value!.Value;
        var currency = request.Currency.Value!.ToUpperInvariant();
        var direction = request.Direction.Value!;
        var category = request.Category.Value ?? FxFinancingCategories.Operational;
        var ofYear = await rates.ListAsync(r => r.TenantId != null && r.FiscalYear == year && r.Currency == currency, cancellationToken).ConfigureAwait(false);
        var own = ofYear.FirstOrDefault(r => string.Equals(r.Direction, direction, StringComparison.Ordinal) && string.Equals(r.Category, category, StringComparison.Ordinal));
        var exists = own is not null;
        var row = own ?? new FxSafeHarbourRate { FiscalYear = year, Currency = currency, Direction = direction, Category = category };
        row.MinLendingRate = Rate(request.MinLendingRate.Value);
        row.MaxBorrowingRate = Rate(request.MaxBorrowingRate.Value);
        row.CircularReference = request.CircularReference.Value;
        row.Notes = request.Notes.Value;
        if (exists)
        {
            rates.Update(row);
        }
        else
        {
            await rates.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SafeHarbourRateDto>(row);
    }
}
