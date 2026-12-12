// <copyright file="GetRibaPortfolioQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Shows the Ri.Ba. portfolio, optionally of one bank account and a range of due dates. The values are the raw query strings, so the
/// validator can answer like the Laravel request validation.
/// </summary>
/// <param name="BankAccountId">The bank account to keep.</param>
/// <param name="DueFrom">The first due date to keep (yyyy-MM-dd).</param>
/// <param name="DueTo">The last due date to keep (yyyy-MM-dd).</param>
public sealed record GetRibaPortfolioQuery(string? BankAccountId, string? DueFrom, string? DueTo) : IQuery<RibaPortfolioDto>;
