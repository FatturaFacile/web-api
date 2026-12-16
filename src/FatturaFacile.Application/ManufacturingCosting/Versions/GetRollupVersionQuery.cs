// <copyright file="GetRollupVersionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Reads a version.</summary>
/// <param name="Id">The version.</param>
public sealed record GetRollupVersionQuery(Guid Id) : IQuery<RollupVersionDto>;
