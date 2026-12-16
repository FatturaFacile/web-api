// <copyright file="DunningDossierStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The statuses of an enforcement dossier.</summary>
public static class DunningDossierStatuses
{
    /// <summary>Assembled, not yet handed to the enforcement office.</summary>
    public const string Generated = "generated";

    /// <summary>Handed to the enforcement office.</summary>
    public const string Submitted = "submitted";

    /// <summary>Gets the statuses of a dossier that is still being worked on.</summary>
    public static IReadOnlyList<string> Open { get; } = [Generated, Submitted];
}
