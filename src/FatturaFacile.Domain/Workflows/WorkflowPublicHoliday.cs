// <copyright file="WorkflowPublicHoliday.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>A generated public holiday.</summary>
/// <param name="Date">The day.</param>
/// <param name="Name">The name.</param>
/// <param name="Type">The kind, one of <see cref="WorkflowHolidayTypes"/>.</param>
/// <param name="Region">The country, canton or city.</param>
public sealed record WorkflowPublicHoliday(DateOnly Date, string Name, string Type, string? Region);
