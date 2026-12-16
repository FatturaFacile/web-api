// <copyright file="UpdateInsurancePolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Changes a credit insurance policy; only the fields that are sent change.</summary>
public sealed record UpdateInsurancePolicyCommand : ICommand<InsurancePolicyDto>, ITransactionalRequest, IInsurancePolicyBody
{
    /// <summary>Gets the policy.</summary>
    public Guid Id { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Insurer { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PolicyNumber { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> StartsOn { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> EndsOn { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Currency { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> CoveragePercentage { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MaxTotalCover { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Status { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
