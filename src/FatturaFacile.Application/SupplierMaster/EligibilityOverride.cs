// <copyright file="EligibilityOverride.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The override that covers a stage.</summary>
/// <param name="Id">The override.</param>
/// <param name="Reason">The justification.</param>
/// <param name="ValidUntil">The last valid day.</param>
public sealed record EligibilityOverride(Guid Id, string Reason, DateOnly? ValidUntil);
