// <copyright file="GpsPoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>A position taken at the moment of a clock event.</summary>
/// <param name="Lat">The latitude.</param>
/// <param name="Lng">The longitude.</param>
public sealed record GpsPoint(decimal Lat, decimal Lng);
