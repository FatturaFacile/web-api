// <copyright file="ExpenseViewer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Who is looking at the expense reports.</summary>
/// <param name="UserId">The current user.</param>
/// <param name="IsManager">True for the people who see and decide every report of the company.</param>
/// <param name="IsFinance">True for the people who pay the reports.</param>
public sealed record ExpenseViewer(Guid UserId, bool IsManager, bool IsFinance);
