// <copyright file="RibaStatusTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// The receipts of one status of the Ri.Ba. portfolio.
/// </summary>
/// <param name="Count">The number of receipts.</param>
/// <param name="Amount">The sum of their amounts.</param>
public sealed record RibaStatusTotalDto(int Count, decimal Amount);
