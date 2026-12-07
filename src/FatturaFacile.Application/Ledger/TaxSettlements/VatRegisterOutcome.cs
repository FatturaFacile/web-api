// <copyright file="VatRegisterOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The answer to a register request: the register, and the CSV file when that format was asked for.
/// </summary>
/// <param name="Register">The register.</param>
/// <param name="File">The CSV file, or <see langword="null"/> for JSON.</param>
public sealed record VatRegisterOutcome(VatRegisterDto Register, LedgerExportFile? File);
