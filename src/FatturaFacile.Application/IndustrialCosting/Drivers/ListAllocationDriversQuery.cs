// <copyright file="ListAllocationDriversQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>Lists the own and shared drivers.</summary>
public sealed record ListAllocationDriversQuery : IQuery<IReadOnlyList<AllocationDriverDto>>;
