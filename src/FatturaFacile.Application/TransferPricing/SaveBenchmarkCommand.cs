// <copyright file="SaveBenchmarkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Registers an own benchmark study, or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveBenchmarkCommand : ICommand<BenchmarkDto>, ITransactionalRequest
{
    /// <summary>Gets the study to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the service category.</summary>
    public Optional<string?> ServiceCategory { get; init; }

    /// <summary>Gets the OECD method.</summary>
    public Optional<string?> TpMethod { get; init; }

    /// <summary>Gets the profit level indicator.</summary>
    public Optional<string?> ProfitLevelIndicator { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the cross-border axis.</summary>
    public Optional<string?> JurisdictionAxis { get; init; }

    /// <summary>Gets the reference of the study.</summary>
    public Optional<string?> StudyReference { get; init; }

    /// <summary>Gets the number of comparables.</summary>
    public Optional<int?> SampleSize { get; init; }

    /// <summary>Gets the minimum.</summary>
    public Optional<decimal?> MinValue { get; init; }

    /// <summary>Gets the first quartile.</summary>
    public Optional<decimal?> Q1Value { get; init; }

    /// <summary>Gets the median.</summary>
    public Optional<decimal?> MedianValue { get; init; }

    /// <summary>Gets the third quartile.</summary>
    public Optional<decimal?> Q3Value { get; init; }

    /// <summary>Gets the maximum.</summary>
    public Optional<decimal?> MaxValue { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets whether the study is used.</summary>
    public Optional<bool?> IsActive { get; init; }
}
