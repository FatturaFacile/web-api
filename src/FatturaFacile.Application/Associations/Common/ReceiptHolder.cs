// <copyright file="ReceiptHolder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Common;

/// <summary>The frozen holder data printed on a receipt.</summary>
/// <param name="Name">The member name.</param>
/// <param name="Payer">The payer name when it is not the member.</param>
/// <param name="TaxCode">The tax code, on full receipts.</param>
/// <param name="BirthDate">The birth date, on full receipts.</param>
/// <param name="Email">The email, on full receipts.</param>
/// <param name="Address">The billing address, on full receipts.</param>
public sealed record ReceiptHolder(string Name, string? Payer, string? TaxCode = null, string? BirthDate = null, string? Email = null, string? Address = null);
