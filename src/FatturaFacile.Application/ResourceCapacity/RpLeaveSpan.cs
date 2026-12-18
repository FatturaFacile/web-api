// <copyright file="RpLeaveSpan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>An approved leave. No total means whole days; a total below the capacity of the span is spread over its working days.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="TotalHours">The hours off, or null for whole days.</param>
public sealed record RpLeaveSpan(DateOnly From, DateOnly To, decimal? TotalHours = null);
