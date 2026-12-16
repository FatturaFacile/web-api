// <copyright file="GetVersionTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Reads the cost tree of one root item of a version, the first root when none is given.</summary>
/// <param name="Id">The version.</param>
/// <param name="RootItemId">The root item.</param>
public sealed record GetVersionTreeQuery(Guid Id, string? RootItemId) : IQuery<IReadOnlyList<RollupNodeDto>>;
