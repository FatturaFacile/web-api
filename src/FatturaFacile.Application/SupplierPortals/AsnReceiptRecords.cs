// <copyright file="AsnReceiptRecords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The goods receipts a notice can be linked to.
/// </summary>
/// <param name="Receipts">The receipts.</param>
/// <param name="Lines">Their lines.</param>
public sealed record AsnReceiptRecords(IRepository<PurchaseReceipt> Receipts, IRepository<PurchaseReceiptLine> Lines);
