// <copyright file="UpdatePolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Replaces a dunning policy and its levels.</summary>
public sealed record UpdatePolicyCommand : PolicyFields, ICommand<PolicyDto>, ITransactionalRequest
{
    /// <summary>Gets the policy.</summary>
    public Guid Id { get; init; }
}
