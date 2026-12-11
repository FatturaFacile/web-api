// <copyright file="GetLotGraphQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Reads the genealogy graph of a lot.
/// </summary>
/// <param name="Id">The lot.</param>
/// <param name="Direction">"backward", "forward" or "both" (anything else, or nothing, means "both").</param>
public sealed record GetLotGraphQuery(Guid Id, string? Direction) : IQuery<LotGraphDto>;
