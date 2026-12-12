// <copyright file="PortfolioEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The entry an event of an effect books.
/// </summary>
/// <param name="Effect">The effect.</param>
/// <param name="SourceType">The source document type.</param>
/// <param name="NumberPrefix">The prefix of the entry number.</param>
/// <param name="Date">The posting date.</param>
/// <param name="Description">The description.</param>
/// <param name="BankAccountId">The company bank account the "bank" lines use.</param>
/// <param name="Lines">The lines.</param>
public sealed record PortfolioEntry(
    PortfolioEffect Effect,
    string SourceType,
    string NumberPrefix,
    DateOnly Date,
    string Description,
    Guid? BankAccountId,
    IReadOnlyList<PortfolioLine> Lines);
