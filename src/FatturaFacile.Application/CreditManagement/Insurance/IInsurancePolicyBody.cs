// <copyright file="IInsurancePolicyBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>The fields of a credit insurance policy.</summary>
public interface IInsurancePolicyBody
{
    /// <summary>Gets the insurer.</summary>
    public Optional<string?> Insurer { get; }

    /// <summary>Gets the policy number.</summary>
    public Optional<string?> PolicyNumber { get; }

    /// <summary>Gets the first day of the policy.</summary>
    public Optional<DateOnly?> StartsOn { get; }

    /// <summary>Gets the last day of the policy.</summary>
    public Optional<DateOnly?> EndsOn { get; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; }

    /// <summary>Gets the percentage of a loss the insurer pays.</summary>
    public Optional<decimal?> CoveragePercentage { get; }

    /// <summary>Gets the most the covers granted under the policy can add up to.</summary>
    public Optional<decimal?> MaxTotalCover { get; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}
