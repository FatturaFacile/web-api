// <copyright file="IntrastatTransmissionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The outcomes of a transmission attempt.</summary>
public static class IntrastatTransmissionStatuses
{
    /// <summary>The file was built and is ready to be sent.</summary>
    public const string Generated = "generated";

    /// <summary>The declaration did not pass the checks, so no file was built.</summary>
    public const string Failed = "failed";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Generated, Failed];
}
