// <copyright file="GetHolidayCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Generates the statutory holidays of a country and year.</summary>
/// <param name="Country">The country, CH or IT; Switzerland when not sent.</param>
/// <param name="Year">The year, the current one when not sent.</param>
/// <param name="CantonOrProvinceCode">The Swiss canton.</param>
/// <param name="MunicipalityName">The Italian municipality.</param>
/// <param name="MunicipalityPatronSaintDate">The day of the patron saint (MM-DD).</param>
/// <param name="MunicipalityPatronSaintName">The patron saint.</param>
public sealed record GetHolidayCatalogQuery(
    string? Country,
    int? Year,
    string? CantonOrProvinceCode,
    string? MunicipalityName,
    string? MunicipalityPatronSaintDate,
    string? MunicipalityPatronSaintName) : IRequest<LmHolidayCatalogDto>;
