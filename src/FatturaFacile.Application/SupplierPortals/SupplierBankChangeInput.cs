// <copyright file="SupplierBankChangeInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A bank detail change as sent.</summary>
/// <param name="SupplierId">The supplier; ignored on the portal.</param>
/// <param name="AccountHolder">The account holder.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="Bic">The BIC.</param>
/// <param name="BankName">The bank.</param>
/// <param name="Reason">The reason.</param>
public sealed record SupplierBankChangeInput(Guid? SupplierId, string? AccountHolder, string? Iban, string? Bic, string? BankName, string? Reason);
