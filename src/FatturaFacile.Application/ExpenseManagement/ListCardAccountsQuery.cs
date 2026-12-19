// <copyright file="ListCardAccountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Lists the active corporate cards.</summary>
public sealed record ListCardAccountsQuery : IQuery<IReadOnlyList<ExpenseCardAccountDto>>;
