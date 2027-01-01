// <copyright file="EchelonNeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The echelon need.</summary>
/// <param name="NeededQuantity">The needed quantity.</param>
/// <param name="TransferredQuantity">The transferred quantity.</param>
/// <param name="PurchaseQuantity">The purchase quantity.</param>
/// <param name="Transfers">The transfers.</param>
public sealed record EchelonNeed(double NeededQuantity, double TransferredQuantity, double PurchaseQuantity, IReadOnlyList<EchelonTransfer> Transfers);
