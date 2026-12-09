// <copyright file="LookupKeyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Lookups;

/// <summary>
/// A checklist point; the label is translated by the client.
/// </summary>
/// <param name="Key">The key of the point.</param>
public sealed record LookupKeyDto(string Key);
