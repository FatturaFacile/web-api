// <copyright file="PreservationManifestDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The manifest of a package: what it holds, written when it is closed and sealed by its hash.</summary>
/// <param name="DocumentClass">The class of document.</param>
/// <param name="Name">The name of the package.</param>
/// <param name="PeriodFrom">The first day of the period.</param>
/// <param name="PeriodTo">The last day of the period.</param>
/// <param name="Items">The documents, in sequence.</param>
public sealed record PreservationManifestDocument(
    string DocumentClass,
    string Name,
    DateOnly? PeriodFrom,
    DateOnly? PeriodTo,
    IReadOnlyList<PreservationManifestEntry> Items);
