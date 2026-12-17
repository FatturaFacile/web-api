// <copyright file="DiffBomsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Compares two revisions.</summary>
/// <param name="Id">The first revision.</param>
/// <param name="OtherId">The second revision.</param>
public sealed record DiffBomsQuery(Guid Id, Guid OtherId) : IQuery<BomRevisionDiffDto>;
