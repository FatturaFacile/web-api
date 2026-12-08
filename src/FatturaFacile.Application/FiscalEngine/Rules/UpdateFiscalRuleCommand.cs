// <copyright file="UpdateFiscalRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Changes a rule of the company; only the fields sent change.
/// </summary>
public sealed record UpdateFiscalRuleCommand : ICommand<FiscalRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the rule.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the numeric value.</summary>
    public Optional<decimal?> ValueDecimal { get; init; }

    /// <summary>Gets the structured value (an object or an array).</summary>
    public Optional<JsonElement?> Value { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets whether the rule is used.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the legal source.</summary>
    public Optional<string?> LegalReference { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
