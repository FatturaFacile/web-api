// <copyright file="ProfileDecisionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Body of a decision about a profile change.</summary>
/// <param name="Note">The note.</param>
public sealed record ProfileDecisionInput(string? Note);
