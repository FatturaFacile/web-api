// <copyright file="UpdatePflDependencyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Changes the type or lag of a link.</summary>
public sealed record UpdatePflDependencyCommand : ICommand<PflDependencyDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the link.</summary>
    public Guid DependencyId { get; init; }

    /// <summary>Gets the link type (FS, SS, FF or SF).</summary>
    public Optional<string?> DependencyType { get; init; }

    /// <summary>Gets the lag in days.</summary>
    public Optional<int?> LagDays { get; init; }
}
