// <copyright file="AsnReceiptInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The goods receipt to book on a notice.
/// </summary>
/// <param name="PurchaseReceiptId">The posted goods receipt.</param>
public sealed record AsnReceiptInput(
    Guid? PurchaseReceiptId);
