// <copyright file="PayrollShortTimeCaseKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The reasons a company can ask for short-time work compensation.</summary>
public static class PayrollShortTimeCaseKinds
{
    /// <summary>A loss of work for economic reasons.</summary>
    public const string Economic = "economic";

    /// <summary>A loss of work because of the weather.</summary>
    public const string Weather = "weather";

    /// <summary>A loss of work because of a measure of the authorities.</summary>
    public const string Authority = "authority";

    /// <summary>Another reason.</summary>
    public const string Other = "other";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Economic, Weather, Authority, Other];
}
