// <copyright file="GovTransitionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A change of status.</summary>
/// <param name="Status">The requested status.</param>
/// <param name="Notes">The reason or notes.</param>
public sealed record GovTransitionInput(string? Status, string? Notes = null);
