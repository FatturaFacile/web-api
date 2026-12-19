// <copyright file="SuccessorReadiness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>How ready an employee is to succeed the holder of a position.</summary>
public static class SuccessorReadiness
{
    /// <summary>Ready now.</summary>
    public const string ReadyNow = "ready_now";

    /// <summary>Ready in one to two years.</summary>
    public const string ReadyInOneToTwoYears = "ready_1_2_years";

    /// <summary>Not ready.</summary>
    public const string NotReady = "not_ready";

    /// <summary>Gets the levels.</summary>
    public static IReadOnlyList<string> All { get; } = [ReadyNow, ReadyInOneToTwoYears, NotReady];
}
