// <copyright file="GetExpenseLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Reads the reference data a client needs to enter an expense report.</summary>
public sealed record GetExpenseLookupsQuery : IQuery<ExpenseLookupsDto>;
