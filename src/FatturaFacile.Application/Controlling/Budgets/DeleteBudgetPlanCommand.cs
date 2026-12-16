// <copyright file="DeleteBudgetPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Deletes a plan that is not approved or locked (soft delete).</summary>
/// <param name="Id">The plan.</param>
public sealed record DeleteBudgetPlanCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
