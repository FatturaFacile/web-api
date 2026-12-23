// <copyright file="GenerateIntrastatDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Creates a declaration of a period and fills it from the posted invoices (sales) or the received invoices (purchases) of the period
/// whose partner is in another member state of the European Union.
/// </summary>
public sealed record GenerateIntrastatDeclarationCommand : ICommand<IntrastatDeclarationDto>, ITransactionalRequest
{
    /// <summary>Gets the flow.</summary>
    public Optional<string?> Flow { get; init; }

    /// <summary>Gets the year.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the periodicity.</summary>
    public Optional<string?> Periodicity { get; init; }

    /// <summary>Gets the month or quarter.</summary>
    public Optional<int?> Period { get; init; }

    /// <summary>Gets a value indicating whether the list carries statistical data.</summary>
    public Optional<bool?> IncludesStatisticalData { get; init; }

    /// <summary>Gets a value indicating whether the annual flows are above 20 million euro.</summary>
    public Optional<bool?> HasAnnualFlowsAbove20Million { get; init; }

    /// <summary>Gets what a row that is neither goods with a CN8 code nor classified otherwise is declared as; such rows are skipped when not set.</summary>
    public Optional<string?> UnclassifiedAs { get; init; }

    /// <summary>Gets the values put on the lines when the documents do not tell.</summary>
    public IntrastatLineDefaults Defaults { get; init; } = new();
}
