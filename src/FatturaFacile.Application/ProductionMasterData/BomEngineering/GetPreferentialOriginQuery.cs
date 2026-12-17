// <copyright file="GetPreferentialOriginQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Tests the preferential origin of a revision.</summary>
/// <param name="Id">The revision.</param>
/// <param name="Date">The date of the sub level revisions.</param>
/// <param name="ThresholdPercentage">The admitted non-originating share.</param>
public sealed record GetPreferentialOriginQuery(Guid Id, string? Date, string? ThresholdPercentage) : IQuery<PreferentialOriginDto>;
