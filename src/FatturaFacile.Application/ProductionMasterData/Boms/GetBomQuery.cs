// <copyright file="GetBomQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Reads a revision with its lines.</summary>
/// <param name="Id">The revision.</param>
public sealed record GetBomQuery(Guid Id) : IQuery<BomDto>;
