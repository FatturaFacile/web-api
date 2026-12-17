// <copyright file="NcrFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>The fields of a non-conformity with details.</summary>
public abstract record NcrFields : NcrDetailFields
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the severity.</summary>
    public Optional<string?> Severity { get; init; }

    /// <summary>Gets the owner.</summary>
    public Optional<Guid?> OwnerId { get; init; }

    /// <summary>Gets the root cause.</summary>
    public Optional<string?> RootCause { get; init; }

    /// <summary>Gets the containment action.</summary>
    public Optional<string?> ContainmentAction { get; init; }

    /// <summary>Gets the extended status.</summary>
    public Optional<string?> ExtendedStatus { get; init; }
}
