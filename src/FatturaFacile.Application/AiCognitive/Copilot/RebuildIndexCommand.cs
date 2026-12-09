// <copyright file="RebuildIndexCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Rebuilds the knowledge index of the company (Laravel "AiCopilotController@rebuildIndex"). Unchanged chunks keep their vector, so a
/// second run costs almost nothing.
/// </summary>
public sealed record RebuildIndexCommand : ICommand<IndexRebuildDto>
{
    /// <summary>Gets the limit of the shared job request, from 1 to 500; it has no effect on the rebuild.</summary>
    public Optional<int?> Limit { get; init; }

    /// <summary>Gets the flag of the shared job request; it has no effect on the rebuild.</summary>
    public Optional<bool?> WithAnomalyScan { get; init; }
}
