// <copyright file="FrontierWorkEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A day of the work location ledger.</summary>
/// <param name="Date">The day.</param>
/// <param name="Location">The location.</param>
/// <param name="Fraction">The part of the day worked there.</param>
public sealed record FrontierWorkEntry(DateOnly Date, string Location, decimal Fraction);
