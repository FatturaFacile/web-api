// <copyright file="Leg.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// One line of a journal the <see cref="ReportHarness"/> adds straight to the repositories.
/// </summary>
/// <param name="Account">The account.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProfitCenterId">The profit center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="Description">The line description.</param>
/// <param name="FunctionalDebit">The debit in the accounting currency, when it differs.</param>
/// <param name="FunctionalCredit">The credit in the accounting currency, when it differs.</param>
public sealed record Leg(
    LedgerAccount Account,
    decimal Debit = 0m,
    decimal Credit = 0m,
    Guid? CostCenterId = null,
    Guid? ProfitCenterId = null,
    Guid? ProjectId = null,
    string Description = "Line",
    decimal? FunctionalDebit = null,
    decimal? FunctionalCredit = null);
