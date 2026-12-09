// <copyright file="AcademyProgressStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// The states of a mission for a user.
/// </summary>
public static class AcademyProgressStatuses
{
    /// <summary>The maximum length of a status.</summary>
    public const int MaxLength = 12;

    /// <summary>The mission has no progress row.</summary>
    public const string NotStarted = "not_started";

    /// <summary>The mission is in progress.</summary>
    public const string Started = "started";

    /// <summary>The mission is completed.</summary>
    public const string Completed = "completed";
}
