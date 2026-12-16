// <copyright file="CurrencyPosition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Currencies.Positions;

/// <summary>A position of the company in a foreign currency.</summary>
/// <param name="LineType">What the position is, one of the currency revaluation line types.</param>
/// <param name="Currency">The foreign currency.</param>
/// <param name="Reference">The code of the control account, the IBAN or the code of the register.</param>
/// <param name="AccountId">The ledger account the difference is posted on.</param>
/// <param name="CurrencyBalance">The balance in the currency; a payable is negative.</param>
/// <param name="BookValue">The book value in the functional currency; negative for a payable.</param>
public sealed record CurrencyPosition(string LineType, string Currency, string? Reference, Guid? AccountId, decimal CurrencyBalance, decimal BookValue);
