// <copyright file="ConfirmOrderInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What the supplier writes when confirming an order as it is.</summary>
/// <param name="ConfirmationNumber">The number of the supplier.</param>
/// <param name="Notes">The notes.</param>
public sealed record ConfirmOrderInput(string? ConfirmationNumber, string? Notes);
