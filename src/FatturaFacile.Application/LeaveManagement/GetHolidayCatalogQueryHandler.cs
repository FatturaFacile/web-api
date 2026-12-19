// <copyright file="GetHolidayCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="GetHolidayCatalogQuery"/>.</summary>
/// <param name="clock">The clock.</param>
public sealed class GetHolidayCatalogQueryHandler(TimeProvider clock) : IRequestHandler<GetHolidayCatalogQuery, LmHolidayCatalogDto>
{
    /// <inheritdoc/>
    public Task<LmHolidayCatalogDto> Handle(GetHolidayCatalogQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var country = string.IsNullOrEmpty(request.Country) ? LmCountries.Switzerland : request.Country.ToUpperInvariant();
        var year = request.Year ?? clock.GetUtcNow().Year;
        var holidays = LmHolidayCatalog.Generate(
            country,
            year,
            request.CantonOrProvinceCode,
            request.MunicipalityName,
            request.MunicipalityPatronSaintDate,
            request.MunicipalityPatronSaintName,
            LmSundayHolidayRules.CompensatoryPayOrDay);
        return Task.FromResult(new LmHolidayCatalogDto
        {
            Country = country,
            Year = year,
            Cantons = LmHolidayCatalog.SwissCantons,
            ItalianPatronSaints = LmHolidayCatalog.ItalianPatronSaints,
            Holidays = holidays,
        });
    }
}
