// <copyright file="UnlinkTripExpenseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Detaches an expense from a trip; the expense itself is untouched.</summary>
/// <param name="TripId">The trip.</param>
/// <param name="ExpenseId">The expense.</param>
public sealed record UnlinkTripExpenseCommand(Guid TripId, Guid ExpenseId) : ICommand<Unit>, ITransactionalRequest;
