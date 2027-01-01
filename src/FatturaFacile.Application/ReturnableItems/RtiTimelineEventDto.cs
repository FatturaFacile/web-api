// <copyright file="RtiTimelineEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One movement or sanitation cycle.</summary>
public sealed record RtiTimelineEventDto(string Kind, DateOnly? At, Guid Id, string Type, string? Number, string? Status, string? Notes);
