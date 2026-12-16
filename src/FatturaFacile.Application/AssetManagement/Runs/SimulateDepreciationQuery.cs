// <copyright file="SimulateDepreciationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Shows what a depreciation run would charge, without writing anything.</summary>
public sealed record SimulateDepreciationQuery : DepreciationRunFields, IQuery<DepreciationSimulationDto>;
