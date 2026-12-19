// <copyright file="PipelineStageInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The switches of one stage as a client sends them.</summary>
public sealed record PipelineStageInput
{
    /// <summary>Gets the stage.</summary>
    public Optional<string?> Stage { get; init; }

    /// <summary>Gets a value indicating whether the stage is on.</summary>
    public Optional<bool?> Enabled { get; init; }

    /// <summary>Gets a value indicating whether the stage sends an e-mail on its own.</summary>
    public Optional<bool?> AutoEmail { get; init; }

    /// <summary>Gets the labels by locale.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Labels { get; init; }
}
