// <copyright file="HealthExpenseDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>The facts of a document that a flag copies.</summary>
/// <param name="Number">The document number.</param>
/// <param name="IssueDate">The issue date.</param>
/// <param name="GrossTotal">The gross total.</param>
public sealed record HealthExpenseDocument(string Number, DateOnly IssueDate, decimal GrossTotal);
