// <copyright file="BankAutoMatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// The outcome of a reconciliation run over every open statement line.
/// </summary>
/// <param name="ProcessedTransactions">The open lines the run looked at.</param>
/// <param name="MatchedInvoices">The lines the run reconciled.</param>
public sealed record BankAutoMatchDto(int ProcessedTransactions, int MatchedInvoices);
