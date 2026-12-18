// <copyright file="CreateRpLocalHolidayCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="CreateRpLocalHolidayCommand"/>.</summary>
/// <param name="holidays">The holidays.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateRpLocalHolidayCommandHandler(
    IRepository<RpLocalHoliday> holidays,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateRpLocalHolidayCommand, RpLocalHolidayDto>
{
    /// <inheritdoc/>
    public Task<RpLocalHolidayDto> Handle(CreateRpLocalHolidayCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RpLocalHolidayDto> HandleCoreAsync(CreateRpLocalHolidayCommand request, CancellationToken cancellationToken)
    {
        var holiday = new RpLocalHoliday
        {
            Country = request.Country.Or(fallback: null)!.ToUpperInvariant(),
            RegionCode = request.RegionCode.Or(fallback: null)?.ToUpperInvariant(),
            Municipality = request.Municipality.Or(fallback: null),
            Month = request.Month.Or(fallback: null)!.Value,
            Day = request.Day.Or(fallback: null)!.Value,
            Year = request.Year.Or(fallback: null),
            Name = request.Name.Or(fallback: null)!,
            DayFraction = request.DayFraction.Or(fallback: null) ?? 1m,
        };
        await holidays.AddAsync(holiday, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RpLocalHolidayDto>(holiday);
    }
}
