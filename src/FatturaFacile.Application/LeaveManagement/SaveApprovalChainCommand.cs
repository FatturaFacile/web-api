// <copyright file="SaveApprovalChainCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Creates an approval chain, or replaces the one with the given identifier together with its steps.</summary>
public sealed record SaveApprovalChainCommand : ICommand<LmChainDto>, ITransactionalRequest
{
    /// <summary>Gets the chain to replace, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the leave type code.</summary>
    public string? LeaveType { get; init; }

    /// <summary>Gets the country.</summary>
    public string? Country { get; init; }

    /// <summary>Gets a value indicating whether the chain applies; a chain without the value is active.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets the steps, one to three.</summary>
    public IReadOnlyList<LmChainStepInput>? Steps { get; init; }
}
