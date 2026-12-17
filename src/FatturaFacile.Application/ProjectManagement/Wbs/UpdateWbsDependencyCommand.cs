// <copyright file="UpdateWbsDependencyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Changes type and lag of a WBS link; its ends stay.</summary>
public sealed record UpdateWbsDependencyCommand : ICommand<WbsDependencyDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the link.</summary>
    public Guid DependencyId { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> DependencyType { get; init; }

    /// <summary>Gets the lag.</summary>
    public Optional<int?> LagDays { get; init; }
}
