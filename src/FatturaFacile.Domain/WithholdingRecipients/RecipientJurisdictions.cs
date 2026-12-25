// <copyright file="RecipientJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>Jurisdictions of the recipients module.</summary>
public static class RecipientJurisdictions
{
    /// <summary>Italy.</summary>
    public const string Italy = "IT";

    /// <summary>Switzerland.</summary>
    public const string Switzerland = "CH";

    /// <summary>Gets all jurisdictions.</summary>
    public static IReadOnlyList<string> All { get; } = [Italy, Switzerland];
}
