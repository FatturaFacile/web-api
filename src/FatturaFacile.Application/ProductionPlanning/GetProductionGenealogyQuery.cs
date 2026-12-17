// <copyright file="GetProductionGenealogyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Reads the genealogy of a production order.</summary>
/// <param name="Id">The order.</param>
public sealed record GetProductionGenealogyQuery(Guid Id) : IQuery<ProductionGenealogyDto>;
