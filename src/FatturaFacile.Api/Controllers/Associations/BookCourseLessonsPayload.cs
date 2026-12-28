// <copyright file="BookCourseLessonsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A period.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record BookCourseLessonsPayload(
    DateOnly? From,
    DateOnly? To);
