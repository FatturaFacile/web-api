// <copyright file="DeleteHealthExpenseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Removes the health expense flag of a document.</summary>
/// <param name="Id">The expense.</param>
public sealed record DeleteHealthExpenseCommand(Guid Id) : IRequest<bool>;
