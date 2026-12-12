// <copyright file="OpenBankingStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>The configured provider.</summary>
/// <param name="Driver">The driver.</param>
/// <param name="Available">Whether it can be used.</param>
public sealed record OpenBankingStatusDto(string Driver, bool Available);
