// <copyright file="RunInvoiceItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A line of a recharge invoice.</summary>
/// <param name="Kind">"eligible", "passthrough" or "markup".</param>
/// <param name="Description">The description.</param>
/// <param name="Amount">The amount.</param>
public sealed record RunInvoiceItemDto(string Kind, string Description, string Amount);
