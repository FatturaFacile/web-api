// <copyright file="CapturePflBaselineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Freezes the current plan of a project.</summary>
public sealed record CapturePflBaselineCommand : ICommand<PflBaselineDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the name of the baseline.</summary>
    public Optional<string?> Name { get; init; }
}
