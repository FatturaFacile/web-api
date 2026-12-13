// <copyright file="GetCreditLineDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>Reads the utilisation of the active credit lines per bank account.</summary>
/// <param name="BankAccountId">The bank account to keep.</param>
public sealed record GetCreditLineDashboardQuery(string? BankAccountId) : IQuery<IReadOnlyList<CreditLineBankDto>>;
