// <copyright file="CreatePflWbsNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Adds a WBS node to a portfolio project.</summary>
public sealed record CreatePflWbsNodeCommand : PflWbsNodeFields, ICommand<PflWbsNodeDto>, ITransactionalRequest;
