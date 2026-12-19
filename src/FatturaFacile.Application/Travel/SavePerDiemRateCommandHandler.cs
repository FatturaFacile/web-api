// <copyright file="SavePerDiemRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="SavePerDiemRateCommand"/>.</summary>
/// <param name="rates">The per-diem rates.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePerDiemRateCommandHandler(IRepository<TravelPerDiemRate> rates, TravelActors actors, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SavePerDiemRateCommand, TravelPerDiemRateDto>
{
    /// <inheritdoc/>
    public Task<TravelPerDiemRateDto> Handle(SavePerDiemRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelPerDiemRateDto> HandleCoreAsync(SavePerDiemRateCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureRateMaintainerAsync(cancellationToken).ConfigureAwait(false);
        var existing = await LoadAsync(request.Id, cancellationToken).ConfigureAwait(false);

        var jurisdiction = request.Jurisdiction!;
        var year = request.Year!.Value;
        var scope = request.Scope!;
        var country = string.IsNullOrWhiteSpace(request.Country) ? null : request.Country.Trim().ToUpperInvariant();
        var ownId = existing?.Id ?? Guid.Empty;
        var sameKey = await rates.ListAsync(x => x.Jurisdiction == jurisdiction && x.Year == year && x.Scope == scope && x.Id != ownId, cancellationToken).ConfigureAwait(false);
        if (sameKey.Any(x => string.Equals(x.Country, country, StringComparison.Ordinal)))
        {
            throw TravelErrors.PerDiemRateExists();
        }

        var rate = existing ?? new TravelPerDiemRate();
        rate.Jurisdiction = jurisdiction;
        rate.Year = year;
        rate.Scope = scope;
        rate.Country = country;
        rate.Currency = request.Currency!;
        rate.DailyAmount = TravelRules.Money(request.DailyAmount!.Value);
        rate.TaxFreeDailyAmount = request.TaxFreeDailyAmount is { } taxFree ? TravelRules.Money(taxFree) : null;
        rate.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        if (request.LodgingDeductionPercent is { } lodging)
        {
            rate.LodgingDeductionPercent = TravelRules.Rate(lodging);
        }

        if (request.BreakfastDeductionPercent is { } breakfast)
        {
            rate.BreakfastDeductionPercent = TravelRules.Rate(breakfast);
        }

        if (request.MealDeductionPercent is { } meal)
        {
            rate.MealDeductionPercent = TravelRules.Rate(meal);
        }

        if (request.DeductEachMeal is { } eachMeal)
        {
            rate.DeductEachMeal = eachMeal;
        }

        if (request.HalfDayMinHours is { } halfDay)
        {
            rate.HalfDayMinHours = halfDay;
        }

        if (request.FullDayMinHours is { } fullDay)
        {
            rate.FullDayMinHours = fullDay;
        }

        if (existing is null)
        {
            await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rates.Update(rate);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TravelPerDiemRateDto>(rate);
    }

    private async Task<TravelPerDiemRate?> LoadAsync(Guid? id, CancellationToken cancellationToken)
    {
        if (id is not { } value)
        {
            return null;
        }

        var found = await rates.GetByIdAsync(value, cancellationToken).ConfigureAwait(false);
        return found ?? throw TravelErrors.PerDiemRateNotFound();
    }
}
