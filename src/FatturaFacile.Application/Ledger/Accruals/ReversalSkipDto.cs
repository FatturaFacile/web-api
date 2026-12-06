// <copyright file="ReversalSkipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// An accrual the reversal run skipped.
/// </summary>
/// <param name="AccrualId">The accrual.</param>
/// <param name="Reason">The reason.</param>
public sealed record ReversalSkipDto(Guid AccrualId, string Reason);
