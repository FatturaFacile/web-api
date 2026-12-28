// <copyright file="RetailReturnRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>What to give back.</summary>
/// <param name="PosSaleId">The sale.</param>
/// <param name="PosSessionId">The session that settles it.</param>
/// <param name="RefundMethod">How the value goes back.</param>
/// <param name="Reason">Why.</param>
/// <param name="Lines">The quantity by line of the sale, or null for everything left.</param>
public sealed record RetailReturnRequest(
    Guid PosSaleId,
    Guid PosSessionId,
    string RefundMethod,
    string? Reason,
    IReadOnlyDictionary<Guid, decimal>? Lines);
