// <copyright file="ListRpResourcesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Lists the employees that can be planned today.</summary>
/// <param name="DepartmentId">The department filter.</param>
public sealed record ListRpResourcesQuery(string? DepartmentId) : IQuery<IReadOnlyList<RpResourceDto>>;
