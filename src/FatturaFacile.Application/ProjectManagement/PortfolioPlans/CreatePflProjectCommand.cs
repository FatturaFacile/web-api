// <copyright file="CreatePflProjectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Creates a portfolio project.</summary>
public sealed record CreatePflProjectCommand : PflProjectFields, ICommand<PflProjectDto>, ITransactionalRequest;
