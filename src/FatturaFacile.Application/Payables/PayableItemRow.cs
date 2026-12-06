// <copyright file="PayableItemRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// An open item with what the presentation needs next to it: the supplier name, its cash discount at the reference day and the
/// payment run that reserves it (Laravel "OpenItemService::decorate").
/// </summary>
/// <param name="Item">The open item.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="Skonto">The cash discount at the reference day.</param>
/// <param name="PaymentRunId">The payment run that reserves the item.</param>
public sealed record PayableItemRow(PayableOpenItem Item, string SupplierName, SkontoResult Skonto, Guid? PaymentRunId);
