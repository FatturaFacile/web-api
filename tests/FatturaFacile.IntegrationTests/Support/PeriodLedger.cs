// <copyright file="PeriodLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The identifiers of a seeded period ledger.
/// </summary>
/// <param name="Year">The fiscal year.</param>
/// <param name="Debit">The receivables account.</param>
/// <param name="Credit">The revenue account.</param>
/// <param name="RetainedEarnings">The retained earnings account.</param>
/// <param name="Periods">The periods by date.</param>
public sealed record PeriodLedger(string Year, string Debit, string Credit, string RetainedEarnings, IReadOnlyList<string> Periods);
