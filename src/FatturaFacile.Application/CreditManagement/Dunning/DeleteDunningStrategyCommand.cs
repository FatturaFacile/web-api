// <copyright file="DeleteDunningStrategyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Deletes a dunning strategy and its steps.</summary>
/// <param name="Id">The strategy.</param>
public sealed record DeleteDunningStrategyCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
