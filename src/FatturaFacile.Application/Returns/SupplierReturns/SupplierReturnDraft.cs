// <copyright file="SupplierReturnDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// A return to the supplier to store, before it is checked.
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="WarehouseId">The warehouse the goods leave.</param>
/// <param name="RmaId">The return authorisation the goods came back with.</param>
/// <param name="ReasonCode">The reason code.</param>
/// <param name="Carrier">The carrier.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="Currency">The currency, or <see langword="null"/> for the default one.</param>
/// <param name="CreditExpected">The credit expected, or <see langword="null"/> for the value of the lines.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Lines">The lines.</param>
public sealed record SupplierReturnDraft(
    Guid SupplierId,
    Guid? WarehouseId,
    Guid? RmaId,
    string? ReasonCode,
    string? Carrier,
    string? TrackingNumber,
    string? Currency,
    decimal? CreditExpected,
    string? Notes,
    IReadOnlyList<SupplierReturnDraftLine> Lines);
