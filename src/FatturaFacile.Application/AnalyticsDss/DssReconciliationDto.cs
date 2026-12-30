// <copyright file="DssReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The proof that the analytical figures agree with the ledger.</summary>
/// <param name="Variance">The sum of the absolute differences.</param>
/// <param name="AccountsChecked">The number of accounts compared.</param>
/// <param name="Mismatches">The accounts that differ.</param>
/// <param name="SnapshotVariance">The difference of stored snapshots; always zero as nothing is materialized.</param>
public sealed record DssReconciliationDto(decimal Variance, int AccountsChecked, IReadOnlyList<DssMismatchDto> Mismatches, decimal SnapshotVariance);
