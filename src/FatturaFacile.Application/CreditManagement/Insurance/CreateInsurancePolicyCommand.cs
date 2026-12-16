// <copyright file="CreateInsurancePolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Records a credit insurance policy; it is active unless a status is sent.</summary>
public sealed record CreateInsurancePolicyCommand : ICommand<InsurancePolicyDto>, ITransactionalRequest, IInsurancePolicyBody
{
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
