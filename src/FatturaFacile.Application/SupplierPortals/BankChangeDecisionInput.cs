// <copyright file="BankChangeDecisionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A step on a bank detail change.</summary>
/// <param name="Note">The callback note.</param>
/// <param name="Comment">The approval comment.</param>
/// <param name="Reason">The rejection reason.</param>
public sealed record BankChangeDecisionInput(string? Note, string? Comment, string? Reason);
