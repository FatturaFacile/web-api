// <copyright file="SavePayrollLegalParametersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Saves the legal figures of a topic and year for the company.</summary>
public sealed record SavePayrollLegalParametersCommand : ICommand<PayrollLegalParameterDto>, ITransactionalRequest
{
    /// <summary>Gets the shortest source.</summary>
    public const int MinimumSourceLength = 5;

    /// <summary>Gets the longest source.</summary>
    public const int MaximumSourceLength = 2000;

    /// <summary>Gets the longest name of a figure.</summary>
    public const int MaximumNameLength = 100;

    /// <summary>Gets the topic from the route.</summary>
    public string Topic { get; init; } = string.Empty;

    /// <summary>Gets the calendar year from the route.</summary>
    public int Year { get; init; }

    /// <summary>Gets the figures by name.</summary>
    public Optional<IReadOnlyDictionary<string, decimal>?> Parameters { get; init; }

    /// <summary>Gets the law, the circular or the notice the figures come from.</summary>
    public Optional<string?> Source { get; init; }
}
