// <copyright file="InstantiatePflTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Creates a project from a template; the sent fields override the template.</summary>
public sealed record InstantiatePflTemplateCommand : PflProjectFields, ICommand<PflProjectDto>, ITransactionalRequest
{
    /// <summary>Gets the template.</summary>
    public Guid TemplateId { get; init; }
}
