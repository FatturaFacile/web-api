// <copyright file="InvoiceFiscalCharges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The Italian fiscal charges stored on an issued document and read by the stamp duty and ENASARCO reports.
/// </summary>
/// <param name="StampDutyApplied">Whether the virtual stamp duty applies.</param>
/// <param name="StampDutyAmount">The stamp duty, when stored.</param>
/// <param name="EnasarcoCommissions">The commissions subject to ENASARCO.</param>
/// <param name="EnasarcoAmount">The ENASARCO contribution withheld.</param>
/// <param name="EnasarcoBase">The commissions of documents written before the commissions column.</param>
public sealed record InvoiceFiscalCharges(
    bool StampDutyApplied,
    decimal? StampDutyAmount,
    decimal? EnasarcoCommissions,
    decimal EnasarcoAmount,
    decimal? EnasarcoBase = null);
