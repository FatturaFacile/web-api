// <copyright file="PagoPaIngestedReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.Application.PagoPa;

/// <summary>A receipt that was taken in, and whether it was new.</summary>
/// <param name="Receipt">The stored receipt.</param>
/// <param name="Created">Whether the receipt was stored now; <see langword="false"/> for a receipt that was already known.</param>
public sealed record PagoPaIngestedReceipt(PagoPaRtReceipt Receipt, bool Created);
