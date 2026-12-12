// <copyright file="CashRegisterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// A cash register as the API shows it (Laravel "CashRegisterResource").
/// </summary>
/// <param name="Id">The cash register.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Currency">The currency.</param>
/// <param name="GlAccountId">The ledger account of the cash.</param>
/// <param name="OpeningBalance">The cash the register started with.</param>
/// <param name="CurrentBalance">The cash the register holds now.</param>
/// <param name="LastClosedDate">The last closed day.</param>
/// <param name="IsActive">Whether the register is in use.</param>
public sealed record CashRegisterDto(
    Guid Id,
    string Code,
    string Name,
    string Currency,
    Guid GlAccountId,
    decimal OpeningBalance,
    decimal CurrentBalance,
    DateOnly? LastClosedDate,
    bool IsActive);
