// <copyright file="ProposalDecisionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The decision of the buyer.</summary>
/// <param name="Reason">The reason, required to reject.</param>
public sealed record ProposalDecisionInput(string? Reason);
