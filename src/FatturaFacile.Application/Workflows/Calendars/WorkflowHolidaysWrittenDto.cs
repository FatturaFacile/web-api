// <copyright file="WorkflowHolidaysWrittenDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>The outcome of seeding public holidays.</summary>
/// <param name="Written">The number of days written.</param>
public sealed record WorkflowHolidaysWrittenDto(int Written);
