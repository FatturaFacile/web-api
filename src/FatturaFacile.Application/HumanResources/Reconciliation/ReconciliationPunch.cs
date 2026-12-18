// <copyright file="ReconciliationPunch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>A clock event in local time, as the pairing rule reads it.</summary>
/// <param name="At">The local instant.</param>
/// <param name="Type">The kind of event (In, Out, BreakStart or BreakEnd).</param>
public sealed record ReconciliationPunch(DateTime At, string Type);
