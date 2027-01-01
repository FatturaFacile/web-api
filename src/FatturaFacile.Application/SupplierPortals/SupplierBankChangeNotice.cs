// <copyright file="SupplierBankChangeNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A notice about a bank detail change to one address of a supplier. It never carries the full IBAN.</summary>
/// <param name="Kind">What happened.</param>
/// <param name="RequestId">The request.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Email">The address.</param>
/// <param name="Name">The name of the recipient.</param>
/// <param name="BuyerCompany">The company holding the account data.</param>
/// <param name="MaskedIban">The new IBAN with its middle hidden.</param>
/// <param name="Locale">The language of the recipient, if known.</param>
public sealed record SupplierBankChangeNotice(
    SupplierBankChangeNoticeKind Kind,
    Guid RequestId,
    Guid SupplierId,
    string Email,
    string Name,
    string BuyerCompany,
    string MaskedIban,
    string? Locale);
