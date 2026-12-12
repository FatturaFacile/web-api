// <copyright file="CashPositionRegisterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// A cash register in the cash position.
/// </summary>
/// <param name="Id">The cash register.</param>
/// <param name="Code">The code.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CurrentBalance">The cash in the register.</param>
public sealed record CashPositionRegisterDto(Guid Id, string Code, string Currency, decimal CurrentBalance);
