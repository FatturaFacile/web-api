// <copyright file="ReopenTimeClosingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Reopens a closed month; the reason stays in the history of the working time.</summary>
public sealed record ReopenTimeClosingCommand : ICommand<TimeClosingDto>, ITransactionalRequest
{
    /// <summary>Gets the closing.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
