// <copyright file="GenerateBudgetDriverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Writes the lines of one driver.</summary>
/// <param name="Id">The driver.</param>
public sealed record GenerateBudgetDriverCommand(Guid Id) : ICommand<IReadOnlyList<BudgetLineDto>>, ITransactionalRequest;
