// <copyright file="OpenBankingConnectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>A consent with its latest pull.</summary>
/// <param name="Id">The consent.</param>
/// <param name="Driver">The driver.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="Status">The status.</param>
/// <param name="IsActive">Whether it can still be used.</param>
/// <param name="ExpiresAt">When it expires.</param>
/// <param name="LastSync">The latest pull, if any.</param>
public sealed record OpenBankingConnectionDto(Guid Id, string Driver, string Iban, string Status, bool IsActive, DateTime? ExpiresAt, OpenBankingSyncRunDto? LastSync);
