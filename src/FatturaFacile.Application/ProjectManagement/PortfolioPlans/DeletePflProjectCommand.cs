// <copyright file="DeletePflProjectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Deletes a portfolio project.</summary>
/// <param name="Id">The project.</param>
public sealed record DeletePflProjectCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
