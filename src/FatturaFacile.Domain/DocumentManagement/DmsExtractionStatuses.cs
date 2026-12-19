// <copyright file="DmsExtractionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>The states of a field extraction.</summary>
public static class DmsExtractionStatuses
{
    /// <summary>The driver proposed fields that nobody has decided on.</summary>
    public const string Proposed = "proposed";

    /// <summary>A person confirmed the fields.</summary>
    public const string Confirmed = "confirmed";

    /// <summary>A person rejected the fields.</summary>
    public const string Rejected = "rejected";

    /// <summary>The driver could not propose fields.</summary>
    public const string Failed = "failed";
}
