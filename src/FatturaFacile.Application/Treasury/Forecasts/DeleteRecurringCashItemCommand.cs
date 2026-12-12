// <copyright file="DeleteRecurringCashItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Deletes a recurring cash item.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record DeleteRecurringCashItemCommand(Guid ItemId) : ICommand<Unit>, ITransactionalRequest;
