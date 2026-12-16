// <copyright file="UpdateInsuranceCoverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Changes an insurance cover; only the fields that are sent change and the customer cannot change.</summary>
public sealed record UpdateInsuranceCoverCommand : ICommand<InsuranceCoverDto>, ITransactionalRequest, IInsuranceCoverBody
{
    /// <summary>Gets the cover.</summary>
    public Guid Id { get; init; }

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
