// <copyright file="ListPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Lists the expense policies and their limits.</summary>
public sealed record ListPoliciesQuery : IQuery<IReadOnlyList<ExpensePolicyDto>>;
