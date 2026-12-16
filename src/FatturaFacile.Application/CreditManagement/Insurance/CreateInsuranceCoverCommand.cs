// <copyright file="CreateInsuranceCoverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Records the cover the insurer grants on a customer under a policy; it is granted unless a status is sent.</summary>
public sealed record CreateInsuranceCoverCommand : ICommand<InsuranceCoverDto>, ITransactionalRequest, IInsuranceCoverBody
{
    /// <summary>Gets the policy.</summary>
    public Guid PolicyId { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> CustomerId { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> InsuredLimit { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Status { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> GrantedOn { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> ExpiresOn { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
