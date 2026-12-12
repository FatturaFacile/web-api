// <copyright file="OpenBankingConsentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>A consent.</summary>
/// <param name="Id">The consent.</param>
/// <param name="Driver">The driver.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="Status">The status.</param>
/// <param name="ExpiresAt">When it expires.</param>
public sealed record OpenBankingConsentDto(Guid Id, string Driver, string Iban, string Status, DateTime? ExpiresAt);
