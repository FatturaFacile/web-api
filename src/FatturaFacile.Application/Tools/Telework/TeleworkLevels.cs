// <copyright file="TeleworkLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>The position of a share of telework against the two limits.</summary>
public static class TeleworkLevels
{
    /// <summary>Within the tax limit; exactly on the limit is within it.</summary>
    public const string Ok = "ok";

    /// <summary>Above the tax limit, social security unchanged.</summary>
    public const string Tax = "tax";

    /// <summary>Social security moves too.</summary>
    public const string Social = "social";
}
