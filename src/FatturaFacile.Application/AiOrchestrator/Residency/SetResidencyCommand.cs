// <copyright file="SetResidencyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Policies;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiOrchestrator.Residency;

/// <summary>
/// Sets the data residency mode of the company on the policy of every capability (Laravel "SetTenantAiDataResidencyCommand").
/// </summary>
public sealed record SetResidencyCommand : ICommand<IReadOnlyList<RoutingPolicyDto>>, ITransactionalRequest
{
    /// <summary>Gets the data residency mode (required).</summary>
    public Optional<string?> DataResidencyMode { get; init; }
}
