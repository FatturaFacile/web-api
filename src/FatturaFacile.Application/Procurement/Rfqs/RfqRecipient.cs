// <copyright file="RfqRecipient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Where and in which language a supplier is notified.
/// </summary>
/// <param name="Email">The address, or <see langword="null"/> when the supplier has none.</param>
/// <param name="Locale">The language (it, en, de or fr).</param>
/// <param name="SupplierName">The supplier name.</param>
public sealed record RfqRecipient(string? Email, string Locale, string SupplierName);
