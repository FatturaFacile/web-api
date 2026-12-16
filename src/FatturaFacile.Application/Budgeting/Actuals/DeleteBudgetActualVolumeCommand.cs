// <copyright file="DeleteBudgetActualVolumeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>Deletes an actual volume.</summary>
/// <param name="Id">The volume.</param>
public sealed record DeleteBudgetActualVolumeCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
