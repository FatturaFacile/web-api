// <copyright file="GetChildcareMealCountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Returns the meals to prepare on a day.</summary>
/// <param name="Date">The day, yyyy-MM-dd.</param>
public sealed record GetChildcareMealCountsQuery(string? Date) : IRequest<ChildcareMealCountsDto>;
