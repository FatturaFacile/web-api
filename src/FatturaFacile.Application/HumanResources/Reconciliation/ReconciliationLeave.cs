// <copyright file="ReconciliationLeave.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>A leave request, as the overlap rules read it.</summary>
/// <param name="Id">The request.</param>
/// <param name="Start">The first day.</param>
/// <param name="End">The last day.</param>
/// <param name="Status">The status.</param>
public sealed record ReconciliationLeave(Guid Id, DateOnly Start, DateOnly End, string Status);
