// <copyright file="WorkCalendarSavedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The outcome of saving a work calendar.</summary>
/// <param name="Saved">The number of months saved.</param>
public sealed record WorkCalendarSavedDto(int Saved);
