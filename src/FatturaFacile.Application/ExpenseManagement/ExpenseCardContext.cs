// <copyright file="ExpenseCardContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The cards, matched lines and reports needed to present a page of statement lines.</summary>
/// <param name="Accounts">The cards by identifier.</param>
/// <param name="Lines">The matched expense lines by statement line.</param>
/// <param name="Reports">The reports by identifier.</param>
public sealed record ExpenseCardContext(
    IReadOnlyDictionary<Guid, ExpenseCardAccount> Accounts,
    ILookup<Guid, ExpenseLine> Lines,
    IReadOnlyDictionary<Guid, ExpenseReport> Reports);
