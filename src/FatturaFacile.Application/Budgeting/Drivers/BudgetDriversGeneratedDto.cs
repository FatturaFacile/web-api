// <copyright file="BudgetDriversGeneratedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>The outcome of generating every driver of a version.</summary>
/// <param name="Drivers">The drivers generated.</param>
/// <param name="Lines">The lines written.</param>
public sealed record BudgetDriversGeneratedDto(int Drivers, int Lines);
