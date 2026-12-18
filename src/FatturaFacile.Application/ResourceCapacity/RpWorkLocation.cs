// <copyright file="RpWorkLocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Where an employee works, which decides the holiday calendar.</summary>
/// <param name="Country">The two letter country code.</param>
/// <param name="Region">The canton or province.</param>
/// <param name="Municipality">The municipality.</param>
public sealed record RpWorkLocation(string Country, string? Region, string? Municipality);
