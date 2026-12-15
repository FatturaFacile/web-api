// <copyright file="SimulateRemittanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Computes the totals, advance and credit line impact of a remittance without writing.</summary>
/// <param name="Input">The remittance.</param>
public sealed record SimulateRemittanceQuery(RemittanceInput Input) : IQuery<RemittanceSimulationDto>;
