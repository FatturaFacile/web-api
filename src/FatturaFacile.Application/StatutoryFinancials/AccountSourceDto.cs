// <copyright file="AccountSourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>An account that feeds a statement line.</summary>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Line">The line.</param>
public sealed record AccountSourceDto(string AccountCode, string AccountName, string Amount, string Line);
