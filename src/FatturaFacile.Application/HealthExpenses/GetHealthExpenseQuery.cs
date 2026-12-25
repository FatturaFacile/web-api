// <copyright file="GetHealthExpenseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Reads one flagged expense.</summary>
/// <param name="Id">The expense.</param>
public sealed record GetHealthExpenseQuery(Guid Id) : IRequest<HealthExpenseDto>;
