// <copyright file="RepairInvoicePartInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// What the request states about the invoice line of one spare part of a repair.
/// </summary>
/// <param name="LineId">The spare part line of the repair.</param>
/// <param name="UnitPrice">The sale price of the part; the sale price of its product when not stated.</param>
/// <param name="TaxRate">The VAT rate of the part; the rate of the request when not stated.</param>
public sealed record RepairInvoicePartInput(Optional<Guid?> LineId, Optional<decimal?> UnitPrice, Optional<decimal?> TaxRate);
