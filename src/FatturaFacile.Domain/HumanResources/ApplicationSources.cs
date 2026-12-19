// <copyright file="ApplicationSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Where a candidate application came from.</summary>
public static class ApplicationSources
{
    /// <summary>The public careers page.</summary>
    public const string CareersPage = "careers_page";

    /// <summary>Entered by hand.</summary>
    public const string Manual = "manual";

    /// <summary>A referral.</summary>
    public const string Referral = "referral";

    /// <summary>A job board.</summary>
    public const string JobBoard = "job_board";
}
