// <copyright file="Camt054EntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// An entry of a camt.054 notification, ready to be reconciled.
/// </summary>
/// <param name="Reference">The structured creditor reference.</param>
/// <param name="ReferenceValid">Whether it is a valid QR or ISO 11649 reference.</param>
/// <param name="Amount">The amount as written in the file.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Credit">Whether money was received.</param>
/// <param name="BookingDate">The booking date.</param>
/// <param name="ValueDate">The value date.</param>
/// <param name="Debtor">The name of the payer.</param>
public sealed record Camt054EntryDto(
    string? Reference,
    bool ReferenceValid,
    string Amount,
    string Currency,
    bool Credit,
    string? BookingDate,
    string? ValueDate,
    string? Debtor);
