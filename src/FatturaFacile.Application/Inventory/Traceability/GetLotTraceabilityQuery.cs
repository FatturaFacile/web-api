// <copyright file="GetLotTraceabilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Reads the traceability tree of a lot: back to the lots it was made from, or forward to the lots made from it.
/// </summary>
/// <param name="Id">The lot.</param>
/// <param name="Forward">Whether to walk forward (the "direction=forward" query value); backward otherwise.</param>
public sealed record GetLotTraceabilityQuery(Guid Id, bool Forward) : IQuery<LotTraceNodeDto>;
