// <copyright file="ReversalFailureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// An accrual whose reversal the run could not post.
/// </summary>
/// <param name="AccrualId">The accrual.</param>
/// <param name="Message">The reason the reversal was refused.</param>
public sealed record ReversalFailureDto(Guid AccrualId, string Message);
