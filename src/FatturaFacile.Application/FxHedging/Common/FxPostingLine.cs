// <copyright file="FxPostingLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>A line of a journal entry of the module whose ledger account is already known.</summary>
/// <param name="AccountId">The ledger account.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
/// <param name="Description">The description of the line.</param>
public sealed record FxPostingLine(Guid AccountId, decimal Debit, decimal Credit, string Description);
