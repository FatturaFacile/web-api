// <copyright file="RecalculateEvmCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Costing;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Rolls the costs of a project up and recomputes its earned value, keeping the figures as the snapshot of the day.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record RecalculateEvmCommand(Guid ProjectId) : ICommand<FinancialSummaryDto>, ITransactionalRequest;
