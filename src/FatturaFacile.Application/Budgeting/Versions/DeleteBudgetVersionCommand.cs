// <copyright file="DeleteBudgetVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Deletes a draft version with its lines and drivers.</summary>
/// <param name="Id">The version.</param>
public sealed record DeleteBudgetVersionCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
