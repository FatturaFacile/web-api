// <copyright file="AnomalyCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The anomalies of an employee by severity.</summary>
/// <param name="Blocking">The blocking anomalies.</param>
/// <param name="Warning">The warnings.</param>
public sealed record AnomalyCountsDto(int Blocking, int Warning);
