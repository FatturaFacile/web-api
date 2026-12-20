// <copyright file="PreservationDossierStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>The states of a procedure dossier.</summary>
public static class PreservationDossierStatuses
{
    /// <summary>The dossier is written and waits for approval.</summary>
    public const string Draft = "draft";

    /// <summary>The dossier is approved and in force.</summary>
    public const string Approved = "approved";

    /// <summary>A later dossier was approved and replaced this one.</summary>
    public const string Superseded = "superseded";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Approved, Superseded];
}
