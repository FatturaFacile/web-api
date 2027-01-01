// <copyright file="OwnBankChangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A bank detail change as the supplier sees it.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Status">The status.</param>
/// <param name="AccountHolder">The account holder.</param>
/// <param name="IbanMasked">The IBAN with the middle hidden.</param>
/// <param name="CreatedAt">Request time.</param>
/// <param name="RejectionReason">Why rejected.</param>
public sealed record OwnBankChangeDto(Guid Id, string Status, string AccountHolder, string? IbanMasked, DateTime? CreatedAt, string? RejectionReason);
