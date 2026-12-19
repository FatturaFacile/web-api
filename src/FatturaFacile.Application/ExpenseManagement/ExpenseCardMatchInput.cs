// <copyright file="ExpenseCardMatchInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>An expense line the client matches to a card statement line.</summary>
/// <param name="ExpenseLineId">The expense line.</param>
/// <param name="Amount">The part of the statement line the expense covers.</param>
public sealed record ExpenseCardMatchInput(Guid? ExpenseLineId, decimal? Amount);
