// <copyright file="GenerateBudgetDriversCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Generates every active driver of a draft version.</summary>
/// <param name="VersionId">The version.</param>
public sealed record GenerateBudgetDriversCommand(Guid VersionId) : ICommand<BudgetDriversGeneratedDto>, ITransactionalRequest;
