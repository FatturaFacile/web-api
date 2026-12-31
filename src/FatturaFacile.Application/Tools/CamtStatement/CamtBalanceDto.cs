// <copyright file="CamtBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>A balance of a statement.</summary>
/// <param name="Amount">The amount, negative when the account is overdrawn.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Date">The day of the balance.</param>
public sealed record CamtBalanceDto(decimal Amount, string Currency, DateOnly? Date);
