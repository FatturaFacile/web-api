// <copyright file="GetResourceCapacityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>Reads the weekly planned load of people against their capacity.</summary>
/// <param name="From">The first day of the window (yyyy-MM-dd).</param>
/// <param name="To">The last day of the window; at most 26 weeks after the first.</param>
/// <param name="UserId">Only this person.</param>
public sealed record GetResourceCapacityQuery(string? From, string? To, Guid? UserId) : IQuery<IReadOnlyList<PersonCapacityDto>>;
