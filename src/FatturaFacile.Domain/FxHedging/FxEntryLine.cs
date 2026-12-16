// <copyright file="FxEntryLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>
/// One line of a generated accounting entry (Laravel "ProposedEntryLine"). The ledger account is found through the mapping of the role of the company.
/// </summary>
/// <param name="Role">The posting role, one of <see cref="FxAccountRoles"/>.</param>
/// <param name="Debit">The debit amount.</param>
/// <param name="Credit">The credit amount.</param>
/// <param name="Description">The description.</param>
public sealed record FxEntryLine(string Role, decimal Debit, decimal Credit, string Description);
