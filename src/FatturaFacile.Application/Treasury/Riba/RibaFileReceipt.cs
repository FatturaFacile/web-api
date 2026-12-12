// <copyright file="RibaFileReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// A receipt of a Ri.Ba. file with the number and date of the invoice it collects.
/// </summary>
/// <param name="Receipt">The receipt.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
public sealed record RibaFileReceipt(RibaReceipt Receipt, string? InvoiceNumber, DateOnly? InvoiceDate);
