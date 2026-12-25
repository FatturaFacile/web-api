// <copyright file="DssMismatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>An account whose analytical balance differs from the ledger.</summary>
/// <param name="AccountId">The account.</param>
/// <param name="Ledger">The ledger balance.</param>
/// <param name="Mart">The analytical balance.</param>
/// <param name="Variance">The difference.</param>
public sealed record DssMismatchDto(Guid AccountId, decimal Ledger, decimal Mart, decimal Variance);
