// <copyright file="ChecklistEntryInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>A checklist point of a request.</summary>
public sealed record ChecklistEntryInput
{
    /// <summary>Gets the point.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the rules it answers.</summary>
    public Optional<string?> Regulation { get; init; }

    /// <summary>Gets the state.</summary>
    public Optional<string?> Status { get; init; }
}
