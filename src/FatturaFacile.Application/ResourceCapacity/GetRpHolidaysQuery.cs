// <copyright file="GetRpHolidaysQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Resolves the holidays of a working location.</summary>
/// <param name="Country">The country, Switzerland when absent.</param>
/// <param name="Region">The canton or province.</param>
/// <param name="Municipality">The municipality.</param>
/// <param name="Year">The year, the current one when absent.</param>
public sealed record GetRpHolidaysQuery(string? Country, string? Region, string? Municipality, string? Year) : IQuery<IReadOnlyList<RpHolidayDto>>;
