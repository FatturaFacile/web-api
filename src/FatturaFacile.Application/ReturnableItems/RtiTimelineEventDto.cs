// <copyright file="RtiTimelineEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One movement or sanitation cycle.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="At">The at.</param>
/// <param name="Id">The identifier.</param>
/// <param name="Type">The type.</param>
/// <param name="Number">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="Notes">The notes.</param>
public sealed record RtiTimelineEventDto(string Kind, DateOnly? At, Guid Id, string Type, string? Number, string? Status, string? Notes);
