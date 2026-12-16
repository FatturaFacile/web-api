// <copyright file="CreateBudgetVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Creates a draft version.</summary>
public sealed record CreateBudgetVersionCommand : BudgetVersionFields, ICommand<BudgetVersionDto>, ITransactionalRequest;
